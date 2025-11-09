# Notification Manager

This solution is built on top of the [CleanArchitecture template](https://github.com/jasontaylordev/CleanArchitecture), so it inherits the same layered structure, MediatR pipeline, and testing conventions.

## The Problem

Most applications need to send notifications, but message content tends to get hard-coded in handlers or parked in JSON files. Over time that makes the copy hard to maintain, difficult to translate, and nearly impossible to audit.

## The Approach

This project introduces a first-class notification manager:

- A `Message` table stores the template for each notification, including subject, body, and delivery flags.
- Handlers declare the notification they rely on with an attribute such as\
  `[NotificationsName(EventNames.CreateReport, nameof(MessageVariables.ReportName), nameof(MessageVariables.Date))]`.\
  That attribute documents which template to use and which variables are available.
- An admin UI surfaces every template so non-developers can review, edit, and localise content without redeploying code.
- When an event fires, the message service pulls the template, substitutes the declared variables, and sends the SMS or email.

The result is a centralised, editable catalogue of notifications that keeps copy consistent across the entire application. No more hard-coded strings scattered through the codebase, and no more guessing which variables are safe to use.

## توضیحات فارسی

این پروژه بر پایه الگوی [CleanArchitecture](https://github.com/jasontaylordev/CleanArchitecture) ساخته شده است و همان ساختار لایه‌ای، پایپ‌لاین MediatR و الگوهای تست آن را به ارث می‌برد.

### مشکل رایج

در بیشتر سیستم‌ها نیاز به ارسال اعلان (پیامک یا ایمیل) وجود دارد، اما متن پیام‌ها معمولاً در کد به‌صورت ثابت نوشته می‌شود یا در فایل‌های JSON نگهداری می‌شود. در طول زمان نگهداری و ترجمه این پیام‌ها دشوار می‌شود و کنترل نسخه مشخصی هم وجود ندارد.

### راه‌حل ما

در این پروژه یک «مدیر اعلان» واقعی پیاده‌سازی شده است:

- جدول `Message` قالب هر اعلان را همراه با عنوان، متن و وضعیت‌های ارسال ذخیره می‌کند.
- هندلرها اعلان مورد نیاز خود را با اتریبیوتی مانند\
  `[NotificationsName(EventNames.CreateReport, nameof(MessageVariables.ReportName), nameof(MessageVariables.Date))]`\
  معرفی می‌کنند تا مشخص شود از کدام قالب استفاده شده و چه متغیرهایی در دسترس است.
- رابط کاربری مدیر سیستم تمامی قالب‌ها را نمایش می‌دهد تا بدون نیاز به تغییر کد بتوان متن‌ها را بازبینی، ویرایش یا بومی‌سازی کرد.
- هنگام وقوع رخداد، سرویس اعلان قالب مربوطه را می‌خواند، متغیرهای معرفی شده را جایگزین می‌کند و پیامک یا ایمیل را ارسال می‌کند.

به این ترتیب یک فهرست متمرکز و قابل ویرایش از اعلان‌ها در اختیار داریم که ثبات متن‌ها را در سطح کل برنامه حفظ می‌کند و دیگر خبری از رشته‌های پراکنده در کد یا حدس زدن متغیرهای مجاز نیست.


