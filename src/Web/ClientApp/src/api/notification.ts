export interface NotificationDto {
  id: number;
  alias?: string;
  language?: string;
  emailContent?: string;
  smsContent?: string;
  isActive: boolean;
  isSms: boolean;
  isEmail: boolean;
}

export interface PaginatedListOfNotificationDto {
  items: NotificationDto[];
  pageNumber: number;
  totalPages: number;
  totalCount: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface GetNotificationDto extends NotificationDto {
  paramNames?: string[];
}

export interface UpdateNotificationPayload {
  id: number;
  alias: string;
  emailContent?: string;
  smsContent?: string;
  isActive: boolean;
  isSms: boolean;
  isEmail: boolean;
}

const BASE_URL = "/api/Notifications";

async function handleJsonResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || `Request failed with status ${response.status}`);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

export async function getNotifications(
  page: number,
  pageSize: number,
  filters?: Record<string, unknown>
): Promise<PaginatedListOfNotificationDto> {
  const body = JSON.stringify({
    page,
    pageSize,
    ...filters,
  });

  const response = await fetch(`${BASE_URL}/list`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body,
  });

  return handleJsonResponse<PaginatedListOfNotificationDto>(response);
}

export async function getNotificationById(id: number): Promise<GetNotificationDto> {
  const response = await fetch(`${BASE_URL}/${id}`, {
    headers: {
      Accept: "application/json",
    },
  });

  return handleJsonResponse<GetNotificationDto>(response);
}

export async function updateNotification(
  id: number,
  data: Omit<UpdateNotificationPayload, "id">
): Promise<string> {
  const response = await fetch(`${BASE_URL}/${id}`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body: JSON.stringify(data),
  });

  return handleJsonResponse<string>(response);
}

export async function exportNotifications(): Promise<Blob> {
  const response = await fetch(`${BASE_URL}/export`, {
    method: "POST",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
    },
    body: JSON.stringify({}),
  });

  const jsonData = await handleJsonResponse<unknown>(response);
  return new Blob([JSON.stringify(jsonData, null, 2)], {
    type: "application/json",
  });
}

export async function importNotifications(data: unknown[]): Promise<number> {
  const response = await fetch(`${BASE_URL}/import`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body: JSON.stringify(data),
  });

  return handleJsonResponse<number>(response);
}


