import React, { ChangeEvent, FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import {
  getNotificationById,
  getNotifications,
  updateNotification,
  exportNotifications,
  importNotifications,
  GetNotificationDto,
  NotificationDto,
} from "../../api/notification";
import "./NotificationContentManager.css";

const PAGE_SIZE_OPTIONS = [5, 10, 20, 50];

const NotificationContentManager: React.FC = () => {
  const [notifications, setNotifications] = useState<NotificationDto[]>([]);
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [pageCount, setPageCount] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [aliasFilterInput, setAliasFilterInput] = useState("");
  const [languageFilterInput, setLanguageFilterInput] = useState("");
  const [appliedAlias, setAppliedAlias] = useState("");
  const [appliedLanguage, setAppliedLanguage] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [selectedId, setSelectedId] = useState<number | null>(null);
  const [selectedNotification, setSelectedNotification] = useState<GetNotificationDto | null>(null);
  const [formState, setFormState] = useState({
    alias: "",
    emailContent: "",
    smsContent: "",
    isActive: false,
    isSms: false,
    isEmail: false,
  });
  const [isSaving, setIsSaving] = useState(false);
  const [importing, setImporting] = useState(false);
  const [statusMessage, setStatusMessage] = useState<string | null>(null);

  const filters = useMemo<Record<string, unknown>>(() => {
    const result: Record<string, unknown> = {};
    if (appliedAlias) {
      result.alias = appliedAlias;
    }
    if (appliedLanguage) {
      result.language = appliedLanguage;
    }
    return result;
  }, [appliedAlias, appliedLanguage]);

  const loadNotifications = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await getNotifications(pageNumber, pageSize, filters);
      setNotifications(response.items);
      setPageCount(Math.max(response.totalPages ?? 1, 1));
      setTotalCount(response.totalCount ?? 0);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load notifications.");
    } finally {
      setLoading(false);
    }
  }, [filters, pageNumber, pageSize]);

  useEffect(() => {
    loadNotifications();
  }, [loadNotifications]);

  useEffect(() => {
    if (!selectedNotification) {
      return;
    }

    setFormState({
      alias: selectedNotification.alias ?? "",
      emailContent: selectedNotification.emailContent ?? "",
      smsContent: selectedNotification.smsContent ?? "",
      isActive: selectedNotification.isActive,
      isSms: selectedNotification.isSms,
      isEmail: selectedNotification.isEmail,
    });
  }, [selectedNotification]);

  async function handleSelectNotification(id: number) {
    if (selectedId === id) {
      return;
    }

    setSelectedId(id);
    setSelectedNotification(null);
    setError(null);
    try {
      const result = await getNotificationById(id);
      setSelectedNotification(result);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load notification.");
    }
  }

  function handleFormChange(event: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) {
    const target = event.target;
    const { name } = target;
    const value = target instanceof HTMLInputElement && target.type === "checkbox" ? target.checked : target.value;
    setFormState((previous) => ({
      ...previous,
      [name]: value,
    }));
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!selectedId) {
      return;
    }

    setIsSaving(true);
    setStatusMessage(null);
    setError(null);
    try {
      await updateNotification(selectedId, {
        alias: formState.alias,
        emailContent: formState.emailContent,
        smsContent: formState.smsContent,
        isActive: formState.isActive,
        isSms: formState.isSms,
        isEmail: formState.isEmail,
      });
      setStatusMessage("Notification updated successfully.");
      await loadNotifications();
      if (selectedId) {
        const refreshed = await getNotificationById(selectedId);
        setSelectedNotification(refreshed);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to update notification.");
    } finally {
      setIsSaving(false);
    }
  }

  async function handleExport() {
    setError(null);
    setStatusMessage(null);
    try {
      const blob = await exportNotifications();
      const url = URL.createObjectURL(blob);
      const anchor = document.createElement("a");
      anchor.href = url;
      anchor.download = `notifications-${new Date().toISOString()}.json`;
      anchor.click();
      URL.revokeObjectURL(url);
      setStatusMessage("Notifications exported successfully.");
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to export notifications.");
    }
  }

  async function handleImport(event: ChangeEvent<HTMLInputElement>) {
    const file = event.target.files?.[0];
    event.target.value = "";
    if (!file) {
      return;
    }

    setImporting(true);
    setError(null);
    setStatusMessage(null);

    try {
      const text = await file.text();
      const parsed = JSON.parse(text);

      if (!Array.isArray(parsed)) {
        throw new Error("Imported file must contain an array of notifications.");
      }

      const importedCount = await importNotifications(parsed as unknown[]);
      setStatusMessage(`Successfully imported ${importedCount} notifications.`);
      await loadNotifications();
    } catch (err) {
      const message =
        err instanceof Error ? err.message : "Failed to import notifications. Ensure the file is valid JSON.";
      setError(message);
    } finally {
      setImporting(false);
    }
  }

  function handleResetFilters() {
    setAliasFilterInput("");
    setLanguageFilterInput("");
    setAppliedAlias("");
    setAppliedLanguage("");
    setPageNumber(1);
  }

  return (
    <div className="notification-content-manager">
      <div className="header">
        <h2>@notificationContentMngr</h2>
        <div className="header-actions">
          <button type="button" onClick={handleExport} disabled={loading}>
            Export JSON
          </button>
          <label className="import-button">
            <span>{importing ? "Importing..." : "Import JSON"}</span>
            <input type="file" accept="application/json" onChange={handleImport} disabled={importing} />
          </label>
        </div>
      </div>

      <section className="filters">
        <form
          onSubmit={(event) => {
            event.preventDefault();
            setAppliedAlias(aliasFilterInput.trim());
            setAppliedLanguage(languageFilterInput.trim());
            setPageNumber(1);
          }}
          className="filter-form"
        >
          <label>
            Alias
            <input
              type="text"
              value={aliasFilterInput}
              onChange={(event) => setAliasFilterInput(event.target.value)}
              placeholder="Search alias"
            />
          </label>
          <label>
            Language
            <input
              type="text"
              value={languageFilterInput}
              onChange={(event) => setLanguageFilterInput(event.target.value)}
              placeholder="Search language"
            />
          </label>
          <div className="filter-actions">
            <button type="submit" disabled={loading}>
              Apply
            </button>
            <button type="button" onClick={handleResetFilters} disabled={loading}>
              Reset
            </button>
          </div>
        </form>
      </section>

      {error && <div className="alert alert-error">{error}</div>}
      {statusMessage && <div className="alert alert-success">{statusMessage}</div>}

      <section className="table-container">
        <div className="table-header">
          <div>
            <strong>Total:</strong> {totalCount}
          </div>
          <div className="pagination-controls">
            <button
              type="button"
              onClick={() => setPageNumber((prev) => Math.max(prev - 1, 1))}
              disabled={pageNumber === 1 || loading}
            >
              Previous
            </button>
            <span>
              Page {pageNumber} of {pageCount || 1}
            </span>
            <button
              type="button"
              onClick={() => setPageNumber((prev) => Math.min(prev + 1, pageCount || prev + 1))}
              disabled={pageNumber >= pageCount || loading}
            >
              Next
            </button>
            <label>
              Page size
              <select
                value={pageSize}
                onChange={(event) => {
                  setPageSize(Number(event.target.value));
                  setPageNumber(1);
                }}
                disabled={loading}
              >
                {PAGE_SIZE_OPTIONS.map((option) => (
                  <option key={option} value={option}>
                    {option}
                  </option>
                ))}
              </select>
            </label>
          </div>
        </div>

        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Alias</th>
              <th>Language</th>
              <th>Active</th>
              <th>SMS</th>
              <th>Email</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {loading ? (
              <tr>
                <td colSpan={7} className="text-center">
                  Loading notifications...
                </td>
              </tr>
            ) : notifications.length === 0 ? (
              <tr>
                <td colSpan={7} className="text-center">
                  No notifications found.
                </td>
              </tr>
            ) : (
              notifications.map((notification) => (
                <tr key={notification.id} className={notification.id === selectedId ? "selected" : ""}>
                  <td>{notification.id}</td>
                  <td>{notification.alias}</td>
                  <td>{notification.language ?? "—"}</td>
                  <td>{notification.isActive ? "Yes" : "No"}</td>
                  <td>{notification.isSms ? "Yes" : "No"}</td>
                  <td>{notification.isEmail ? "Yes" : "No"}</td>
                  <td>
                    <button type="button" onClick={() => handleSelectNotification(notification.id)} disabled={loading}>
                      {notification.id === selectedId ? "Selected" : "View"}
                    </button>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </section>

      <section className="editor">
        {selectedNotification ? (
          <form onSubmit={handleSubmit} className="editor-form">
            <h3>Edit Notification</h3>
            {selectedNotification.paramNames && selectedNotification.paramNames.length > 0 && (
              <div className="param-list">
                <strong>Template parameters:</strong>{" "}
                {selectedNotification.paramNames.map((param) => (
                  <span key={param} className="param-chip">
                    {param}
                  </span>
                ))}
              </div>
            )}
            <label>
              Alias
              <input name="alias" type="text" value={formState.alias} onChange={handleFormChange} required />
            </label>
            <div className="checkbox-group">
              <label>
                <input type="checkbox" name="isActive" checked={formState.isActive} onChange={handleFormChange} />
                Active
              </label>
              <label>
                <input type="checkbox" name="isSms" checked={formState.isSms} onChange={handleFormChange} />
                SMS
              </label>
              <label>
                <input type="checkbox" name="isEmail" checked={formState.isEmail} onChange={handleFormChange} />
                Email
              </label>
            </div>
            <label>
              Email Content
              <textarea
                name="emailContent"
                value={formState.emailContent}
                onChange={handleFormChange}
                rows={6}
                placeholder="Email template content"
              />
            </label>
            <label>
              SMS Content
              <textarea
                name="smsContent"
                value={formState.smsContent}
                onChange={handleFormChange}
                rows={4}
                placeholder="SMS template content"
              />
            </label>
            <div className="form-actions">
              <button type="submit" disabled={isSaving}>
                {isSaving ? "Saving..." : "Save Changes"}
              </button>
            </div>
          </form>
        ) : (
          <div className="placeholder">Select a notification to view and edit its content.</div>
        )}
      </section>
    </div>
  );
};

export default NotificationContentManager;


