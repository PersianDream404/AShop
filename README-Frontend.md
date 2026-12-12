# راهنمای فرانت‌اند AShop

این راهنما بر اساس API فعلی پروژه نوشته شده و مسیر کاربر از ورود به پنل تا ثبت سفارش و پرداخت را توضیح می‌دهد.

## تنظیمات پایه

- `BASE_URL` را برابر آدرس اجرای Web API قرار دهید؛ برای مثال `https://localhost:5001`.
- مسیرهای API نسخه‌بندی نشده‌اند.
- بیشتر endpointها پاسخ را در قالب زیر برمی‌گردانند:

```json
{
  "data": {},
  "message": null,
  "errors": [],
  "statusCode": 200
}
```

در مثال‌های این سند، مقدار موردنیاز فرانت داخل `data` قرار دارد. پاسخ بعضی خطاها یا redirect پرداخت ممکن است این قالب را نداشته باشد.

## بارگذاری و اتصال فایل

برای بارگذاری فایل از `POST /api/FileStore` با `multipart/form-data` و فیلدهای `File` و `Category` استفاده کنید. پاسخ شامل `data.id` و `data.path` است. در درخواست ایجاد یا ویرایش، هر ارجاع فایل را به‌شکل یک شیء مانند `"image": { "url": data.path, "fileId": data.id }` بفرستید. برای پاک‌کردن کامل ارجاع، خود property را `null` کنید؛ خالی‌کردن `fileId` به‌تنهایی مسیر را پاک نمی‌کند.

فایل‌های جدیدی که پس از بارگذاری حداقل ۲۴ ساعت به هیچ ارجاع `FileReference` در Article، Banner، Product یا Settings متصل نشوند، به‌صورت خودکار از ذخیره‌سازی و جدول FileStore حذف می‌شوند. رکوردهای قدیمی FileStore تا زمان تطبیق امن با مسیرهای قبلی، از پاک‌سازی خودکار مستثنا هستند.

## داشبورد مدیریت

| عملیات | روش و مسیر | دسترسی |
|---|---|---|
| دریافت آمار داشبورد | `GET /api/AdminDashboard?months=6&recentOrders=5` | نیازمند Bearer token با نقش `Admin` |

پارامتر `months` بازهٔ نمودار فروش را از ۱ تا ۲۴ ماه و `recentOrders` تعداد سفارش‌های اخیر را از ۱ تا ۲۰ تعیین می‌کند. پاسخ شامل تعداد محصولات، مجموع فروش سفارش‌های پرداخت‌شده (از جمله در حال پردازش، ارسال‌شده و تکمیل‌شده)، فروش امروز، تعداد سفارش‌های ثبت‌شدهٔ امروز، فروش ماهانه، پنج محصول پرفروش و سفارش‌های اخیر است. فروش و پرفروشی بر اساس سفارش‌های پرداخت‌شده و زمان UTC محاسبه می‌شوند. وضعیت سفارش در پاسخ به‌صورت عدد enum ماژول Order است. آمار مشتریان جدید، امتیاز/رضایت و فعالیت‌های اخیر فعلاً برگردانده نمی‌شوند، چون مدل‌های فعلی منبع دادهٔ قابل اتکایی برای آن‌ها ندارند.

## تنظیمات فوتر سایت

فوتر شامل عنوان و لوگو، شماره تلفن ثابت و موبایل، آدرس شرکت، عنوان فهرست دسترسی سریع و عنوان فهرست شبکه‌های اجتماعی است. همچنین فهرست مدارک شرکت (مانند اینماد و تأییدیه‌ها) با عنوان، آدرس تصویر و لینک، و فهرست مزیت‌های فروشگاه با عنوان و نام آیکون دارد. برای لینک‌ها و شبکه‌های اجتماعی امکان فعال‌سازی و مرتب‌سازی وجود دارد.

| عملیات | روش و مسیر | دسترسی |
|---|---|---|
| دریافت فوتر برای نمایش سایت | `GET /api/Settings/Footer` | عمومی؛ فقط لینک‌ها و شبکه‌های فعال را به ترتیب نمایش برمی‌گرداند |
| دریافت تنظیمات برای پنل مدیریت | `GET /api/Settings/Admin/Footer` | نیازمند Bearer token با نقش `Admin`؛ موارد غیرفعال نیز برمی‌گردند |
| ذخیره یا جایگزینی تنظیمات فوتر | `PUT /api/Settings/Admin/Footer` | نیازمند Bearer token با نقش `Admin` |

### تنظیمات عمومی سایت

برای تنظیم لوگو، عنوان و توضیحات سایت:

| عملیات | روش و مسیر | دسترسی |
|---|---|---|
| دریافت تنظیمات جهت نمایش عمومی | `GET /api/Settings/General` | عمومی |
| دریافت تنظیمات در پنل | `GET /api/Settings/Admin/General` | نیازمند Bearer token با نقش `Admin` |
| ذخیره تنظیمات | `PUT /api/Settings/Admin/General` | نیازمند Bearer token با نقش `Admin` |

نمونه‌ی بدنه‌ی ذخیره:

```json
{
  "logo": { "url": "/uploads/site-logo.svg", "fileId": 123 },
  "siteTitle": "فروشگاه نمونه",
  "description": "توضیحات کوتاه فروشگاه"
}
```

تنظیمات عمومی در جدول `GeneralSettings` به‌صورت یک رکورد نگهداری می‌شود. در پاسخ عمومی نیز `logo` به‌صورت شیئی شامل `url` و `fileId`، به‌همراه `siteTitle` و `description` برگردانده می‌شود.

### صفحه درباره ما

عنوان، متن و تصویر صفحه «درباره ما» از تنظیمات ماژول Settings مدیریت می‌شوند:

| عملیات | روش و مسیر | دسترسی |
|---|---|---|
| دریافت محتوای صفحه | `GET /api/Settings/AboutUs` | عمومی |
| دریافت محتوا در پنل | `GET /api/Settings/Admin/AboutUs` | نیازمند Bearer token با نقش `Admin` |
| ایجاد یا ویرایش محتوا | `PUT /api/Settings/Admin/AboutUs` | نیازمند Bearer token با نقش `Admin` |

نمونه‌ی بدنه‌ی ذخیره:

```json
{
  "title": "درباره فروشگاه",
  "content": "متن معرفی فروشگاه...",
  "image": { "url": "/uploads/about-us.jpg", "fileId": 123 }
}
```

تنظیمات این صفحه به‌صورت یک رکورد در جدول `AboutUsSettings` نگهداری می‌شوند. `image` اختیاری است.

بدنه‌ی `PUT` کل تنظیمات فوتر را جایگزین می‌کند. برای افزودن، ویرایش یا حذف لینک، شبکه اجتماعی، مدرک شرکت یا مزیت فروشگاه، فهرست کامل مربوطه را ارسال کنید.

```json
{
  "logo": { "url": "/uploads/site/logo.png", "fileId": 123 },
  "title": "عنوان فوتر",
  "landlinePhone": "02112345678",
  "mobilePhone": "09123456789",
  "companyAddress": "تهران، خیابان نمونه، پلاک ۱",
  "quickLinksTitle": "دسترسی سریع",
  "socialNetworksTitle": "ما را دنبال کنید",
  "quickLinks": [
    { "title": "خانه", "address": "/", "isActive": true, "order": 1 },
    { "title": "تماس با ما", "address": "/contact", "isActive": true, "order": 2 }
  ],
  "socialNetworks": [
    {
      "type": "Instagram",
      "logo": { "url": "/uploads/icons/instagram.svg", "fileId": 124 },
      "address": "https://instagram.com/example",
      "isActive": true,
      "order": 1
    }
  ],
  "companyDocuments": [
    {
      "title": "اینماد",
      "image": { "url": "/uploads/trust/enamad.png", "fileId": 125 },
      "link": "https://trustseal.enamad.ir/?id=123"
    }
  ],
  "storeBenefits": [
    { "title": "ارسال سریع", "iconName": "truck-fast" },
    { "title": "ضمانت اصالت کالا", "iconName": "badge-check" }
  ]
}
```

تنظیمات به‌صورت رابطه‌ای در جدول‌های `FooterSettings`، `FooterQuickLinks`، `FooterSocialNetworks`، `FooterCompanyDocuments` و `FooterStoreBenefits` ذخیره می‌شود. API سایت برای نمایش فوتر از `GET /api/Settings/Footer` استفاده می‌کند.

## تماس با ما

فرم عمومی تماس با ما، نام، شماره تماس، متن پیام و موضوع را دریافت می‌کند. زمان ثبت پیام توسط سرور تعیین می‌شود. موضوع را به‌صورت عدد ارسال کنید:

| مقدار | موضوع |
|---:|---|
| 1 | پیگیری سفارش |
| 2 | مشکل پرداخت |
| 3 | سؤال محصول |
| 4 | پیشنهاد |
| 5 | سایر |

| عملیات | روش و مسیر | دسترسی |
|---|---|---|
| ثبت پیام | `POST /api/Contact` | عمومی |
| مشاهده پیام‌ها | `GET /api/Contact/Admin?pageNumber=1&pageSize=50` | نیازمند Bearer token با نقش `Admin`؛ امکان فیلتر با `q` و `subject` |

نمونه‌ی بدنه‌ی ثبت:

```json
{
  "fullName": "علی رضایی",
  "phoneNumber": "09123456789",
  "message": "لطفاً وضعیت سفارش من را بررسی کنید.",
  "subject": 1
}
```

پاسخ فهرست مدیریت شامل اطلاعات پیام، موضوع و زمان ثبت است و به‌صورت صفحه‌بندی‌شده برمی‌گردد.

## سؤالات متداول

سؤالات متداول شامل متن سؤال و پاسخ است. فهرست عمومی بر اساس شناسه مرتب می‌شود. مدیریت ایجاد، ویرایش و حذف سؤال‌ها به نقش `Admin` نیاز دارد؛ حذف به‌صورت نرم انجام می‌شود.

| عملیات | روش و مسیر | دسترسی |
|---|---|---|
| دریافت فهرست سؤال‌ها | `GET /api/Faq` | عمومی |
| ایجاد سؤال | `POST /api/Faq/Admin` | نیازمند Bearer token با نقش `Admin` |
| ویرایش سؤال | `PUT /api/Faq/Admin/{id}` | نیازمند Bearer token با نقش `Admin` |
| حذف سؤال | `DELETE /api/Faq/Admin/{id}` | نیازمند Bearer token با نقش `Admin`؛ حذف نرم |

نمونه‌ی بدنه‌ی ایجاد یا ویرایش:

```json
{
  "question": "چطور سفارش خود را پیگیری کنم؟",
  "answer": "از بخش سفارش‌های من، وضعیت سفارش را مشاهده کنید."
}
```

## مقالات

مقاله شامل عنوان، slug یکتا، توضیح کوتاه، متن، تصویر، فهرست دسته‌بندی‌ها، تاریخ ایجاد، تاریخ انتشار، وضعیت انتشار، نام نویسنده و شناسه نویسنده است. `AuthorId` هنگام ایجاد مقاله از شناسه کاربر احراز‌شده در توکن گرفته می‌شود؛ آن را در بدنه ارسال نکنید. دسته‌بندی‌های مقاله از دسته‌بندی‌های موجود در ماژول Product انتخاب می‌شوند؛ برای گزینه‌ها از `GET /api/Category/SelectList` استفاده کنید. پاسخ مقاله، `categories` را به‌صورت فهرستی از شناسه، عنوان و slug دسته‌بندی برمی‌گرداند. پاسخ فهرست، خلاصه‌ی مقاله را برمی‌گرداند و متن کامل در دریافت مقاله با slug ارائه می‌شود. `CreatedAt` در سرور تنظیم می‌شود. اگر `IsPublish` برابر `true` باشد و `PublishedAt` ارسال نشود، زمان فعلی UTC به‌عنوان تاریخ انتشار ثبت می‌شود. مقاله‌ی عمومی فقط پس از رسیدن تاریخ انتشار نمایش داده می‌شود.

| عملیات | روش و مسیر | دسترسی |
|---|---|---|
| دریافت مقالات منتشرشده | `GET /api/Articles?pageNumber=1&pageSize=50` | عمومی؛ امکان فیلتر با `q` و `categoryId` |
| دریافت مقاله با slug | `GET /api/Articles/{slug}` | عمومی؛ فقط مقالات منتشرشده |
| دریافت همه مقالات | `GET /api/Articles/Admin?pageNumber=1&pageSize=50` | نیازمند Bearer token با نقش `Admin`؛ شامل پیش‌نویس‌ها |
| دریافت مقاله با شناسه | `GET /api/Articles/Admin/{id}` | نیازمند نقش `Admin` |
| ایجاد مقاله | `POST /api/Articles/Admin` | نیازمند نقش `Admin` |
| ویرایش مقاله | `PUT /api/Articles/Admin/{id}` | نیازمند نقش `Admin` |
| حذف مقاله | `DELETE /api/Articles/Admin/{id}` | نیازمند نقش `Admin`؛ حذف نرم |

نمونه‌ی بدنه‌ی ایجاد یا ویرایش:

```json
{
  "title": "عنوان مقاله",
  "slug": "article-title",
  "shortDescription": "توضیح کوتاه مقاله",
  "content": "متن کامل مقاله",
  "image": { "url": "/uploads/articles/article.png", "fileId": 123 },
  "categoryIds": [12, 15],
  "publishedAt": null,
  "isPublish": true,
  "authorName": "نام نویسنده"
}
```

مقاله‌ها در جدول `Articles` و ارتباط چندبه‌چند آن‌ها در جدول `ArticleCategories` ذخیره می‌شود. همه‌ی شناسه‌های `categoryIds` باید به دسته‌بندی فعال در جدول `ProductCategories` اشاره کنند.

## ورود و پنل کاربر

### ثبت‌نام

`POST /api/Account/Register`

```json
{
  "mobile": "09123456789",
  "password": "your-password"
}
```

موبایل الزامی است و رمز حداقل ۳ کاراکتر دارد. پاسخ شامل `data.tokenResult.token` و `data.info` است. شناسه کاربر در `data.info.id` قرار دارد.

### ورود

`POST /api/Account/Login`

```json
{
  "userName": "09123456789",
  "password": "your-password"
}
```

در حال حاضر مقدار `userName` همان شماره موبایل است. پاسخ:

```json
{
  "data": {
    "tokenResult": {
      "token": "...",
      "expireDate": "..."
    },
    "info": {
      "id": 123,
      "roles": []
    }
  },
  "message": null,
  "errors": [],
  "statusCode": 200
}
```

توکن را امن نگه دارید و برای endpointهای نیازمند ورود ارسال کنید:

```http
Authorization: Bearer <token>
```

### پروفایل کاربر

هر دو endpoint نیازمند Bearer token هستند و فقط به پروفایل کاربر واردشده دسترسی دارند:

| عملیات | روش و مسیر |
|---|---|
| دریافت پروفایل من | `GET /api/Account/Profile` |
| ویرایش پروفایل من | `PUT /api/Account/Profile` |

ویرایش نام و نام‌خانوادگی:

```json
{
  "firstName": "نام",
  "lastName": "نام‌خانوادگی"
}
```

پاسخ شامل `id`، `firstName`، `lastName` و `mobile` است. شماره موبایل فعلاً فقط خواندنی است.

### مدیریت نشانی‌ها

همه مسیرهای زیر نیازمند Bearer token هستند و شناسه کاربر را از توکن می‌گیرند:

| عملیات | روش و مسیر |
|---|---|
| دریافت نشانی‌های من | `GET /api/Account/Address/Addresses` |
| افزودن نشانی | `POST /api/Account/Address/Addresses` |
| ویرایش نشانی | `PUT /api/Account/Address/Addresses/{addressId}` |
| نشانی پیش‌فرض | `PUT /api/Account/Address/Addresses/{addressId}/Default` |
| حذف نشانی | `DELETE /api/Account/Address/Addresses/{addressId}` |

بدنه افزودن و ویرایش:

```json
{
  "title": "خانه",
  "recipientName": "نام گیرنده",
  "province": "تهران",
  "city": "تهران",
  "postalCode": "1234567890",
  "addressLine": "نشانی کامل",
  "mobileNumber": "09123456789",
  "isDefault": true
}
```

## علاقه‌مندی محصولات

هر سه مسیر زیر به Bearer token نیاز دارند. شناسه کاربر از توکن دریافت می‌شود و در درخواست ارسال نمی‌شود:

| عملیات | روش و مسیر |
|---|---|
| افزودن محصول به علاقه‌مندی‌ها | `PUT /api/Product/{productId}/favorite` |
| حذف محصول از علاقه‌مندی‌ها | `DELETE /api/Product/{productId}/favorite` |
| مشاهده علاقه‌مندی‌های من | `GET /api/Product/favorites` |

مسیرهای افزودن و حذف بدنه ندارند. افزودن تکراری بی‌اثر است و حذف محصولی که در فهرست نیست نیز موفق برمی‌گردد. فهرست، محصولات حذف‌نشده را به ترتیب آخرین زمان علاقه‌مندی برمی‌گرداند.

برای کاربران مهمان نیز سه مسیر زیر بدون نیاز به Bearer token در دسترس است. کلاینت باید یک `sessionId` از نوع UUID بسازد و تا زمانی که کاربر مهمان است همان مقدار را نگه دارد:

| عملیات | روش و مسیر |
|---|---|
| افزودن محصول به علاقه‌مندی‌ها | `PUT /api/Product/{productId}/favorite/session/{sessionId}` |
| حذف محصول از علاقه‌مندی‌ها | `DELETE /api/Product/{productId}/favorite/session/{sessionId}` |
| مشاهده علاقه‌مندی‌های نشست | `GET /api/Product/favorites/session/{sessionId}` |

مسیرهای افزودن و حذف بدنه ندارند. افزودن تکراری بی‌اثر است و حذف محصولی که در فهرست نیست نیز موفق برمی‌گردد. در صورت ورود کاربر، این فهرست به علاقه‌مندی‌های حساب کاربری منتقل نمی‌شود و همچنان با `sessionId` قابل دسترسی است.

## فلو ثبت سفارش

### ۱. نگهداری شناسه نشست و سبد

برای هر مرورگر/نشست یک UUID بسازید و آن را در storage پایدار فرانت نگه دارید. اگر سبدی برای آن نشست وجود نداشت:

`POST /api/ShoppingCart`

```json
{
  "sessionId": "c0a80123-4567-489a-9abc-123456789abc"
}
```

`data` پاسخ، شناسه عددی سبد (`cartId`) است. اگر سبد از قبل وجود دارد، از این مسیر استفاده کنید:

`GET /api/ShoppingCart/session/{sessionId}`

سبد فعلی فقط شناسه نشست و کاربر را نگه می‌دارد؛ اقلام سفارش با endpointهای سفارش ثبت می‌شوند، نه در خود سبد.

### اتصال سبد نشست به حساب کاربر

پس از ورود کاربر، برای ادغام سفارش باز سبد نشست با سبد قبلی حساب، شناسه سبد نشست را ارسال کنید:

`PUT /api/ShoppingCart/{cartId}/link-user`

این مسیر به Bearer token نیاز دارد و بدنه ندارد؛ شناسه کاربر فقط از توکن خوانده می‌شود. در صورت وجود سبد قبلی کاربر، اقلام سفارش‌های در انتظار پرداخت ادغام می‌شوند و سفارش‌های قبلی دیگر حفظ و به سبد حساب منتقل می‌شوند. سبد نشست دیگر حذف نخواهد شد مگر پس از انتقال سفارش‌های آن.

### ۲. ساخت سفارش

`POST /api/Order`

```json
{
  "shoppingCartId": 10,
  "shippingAddress": null,
  "mobileNumber": "09123456789"
}
```

`shoppingCartId` الزامی است؛ `shippingAddress` و `mobileNumber` اختیاری‌اند. اگر موبایل ارسال شود باید با `09` و ۱۱ رقم باشد. مقدار `data` پاسخ، `orderId` است. اگر برای همین سبد سفارش در انتظار پرداخت وجود داشته باشد، همان شناسه قبلی برمی‌گردد.

برای دریافت سفارش فعالِ سبد کاربر واردشده:

`GET /api/Order/cart/{cartId}/active`

این مسیر Bearer token می‌خواهد، فقط سبد متعلق به کاربر را می‌پذیرد و تنها سفارش `PendingPayment` با وضعیت عددی `1` را برمی‌گرداند. اگر سفارش فعالی نباشد، پاسخ «سفارش یافت نشد» است. برای سبد مهمان، مسیر `GET /api/Order/session/{sessionId}` را استفاده کنید.

### ۳. افزودن کالاها به سفارش

برای هر کالا:

`POST /api/Order/{orderId}/items`

```json
{
  "productId": 25,
  "quantity": 2
}
```

قیمت را از فرانت ارسال نکنید؛ سرور قیمت محصول را از کاتالوگ می‌خواند. اگر همان محصول دوباره اضافه شود، تعداد قبلی با تعداد جدید جمع می‌شود. تعداد باید بیشتر از صفر باشد.

برای تغییر تعداد:

`PUT /api/Order/{orderId}/items`

```json
{
  "id": 40,
  "quantity": 3
}
```

برای حذف قلم:

`DELETE /api/Order/items/{itemId}`

### ۴. انتخاب نشانی ارسال

ابتدا نشانی‌های کاربر را از endpoint نشانی‌ها دریافت کنید. سپس:

`PUT /api/Order/{orderId}/shipping-address`

با Bearer token و بدنه:

```json
{
  "addressId": 7
}
```

سرور بررسی می‌کند سفارش و نشانی متعلق به کاربر واردشده باشند. سفارش باید در وضعیت `PendingPayment` باشد.

### ۵. مشاهده سفارش‌های من و جزئیات سفارش

این مسیرها نیازمند Bearer token هستند و فقط سفارش‌های کاربر واردشده را برمی‌گردانند؛ نیازی به ارسال `userId` نیست.

فهرست سفارش‌ها صفحه‌بندی‌شده است:

`GET /api/Order/user?pageNumber=1&pageSize=10`

`pageNumber` از ۱ شروع می‌شود و `pageSize` بین ۱ تا ۱۰۰ است (پیش‌فرض: صفحه ۱ با ۱۰ سفارش). پاسخ در `data.list` شامل خلاصه سفارش‌ها (`id`، `totalAmount`، `status`، `createdAt` و `itemCount`) و در `data.pagination` شامل اطلاعات صفحه‌بندی است. سفارش‌ها از جدید به قدیم مرتب می‌شوند.

برای جزئیات یک سفارش:

`GET /api/Order/{orderId}`

این مسیر فقط سفارش متعلق به کاربر واردشده را برمی‌گرداند و برای همه وضعیت‌های سفارش قابل استفاده است. در پاسخ `data`، جزئیات سفارش و `orderItems` قرار می‌گیرند. اگر سفارش وجود نداشته باشد یا متعلق به کاربر دیگری باشد، پاسخ «سفارش یافت نشد» برمی‌گردد. مبلغ نهایی را از پاسخ سرور نمایش دهید؛ از قیمت یا جمع محاسبه‌شده در مرورگر به‌عنوان مبلغ قطعی استفاده نکنید.

### ۶. شروع پرداخت

`POST /api/Order/{orderId}/pay`

```json
{
  "successReturnUrl": "https://frontend.example.com/payment/result",
  "failedReturnUrl": "https://frontend.example.com/payment/result"
}
```

پاسخ موفق:

```json
{
  "data": {
    "gatewayUrl": "https://...",
    "orderTransactionId": 55
  },
  "message": null,
  "errors": [],
  "statusCode": 200
}
```

مرورگر را به `data.gatewayUrl` هدایت کنید. درگاه پس از پرداخت به callback بک‌اند برمی‌گردد؛ فرانت نباید callback را مستقیماً فراخوانی کند. بک‌اند پس از بررسی پرداخت، کاربر را به یکی از URLهای ارسالی برمی‌گرداند و پارامتر `paymentStatus=success` یا `paymentStatus=failed` را اضافه می‌کند. پس از بازگشت، صفحه نتیجه را تازه‌سازی و وضعیت سفارش را دوباره از API بخواند.

وضعیت‌های سفارش در پاسخ فعلی به‌صورت عددی هستند:

| عدد | وضعیت |
|---:|---|
| 1 | `PendingPayment` |
| 2 | `Paid` |
| 3 | `Cancelled` |
| 4 | `Processing` |
| 5 | `Shipped` |
| 6 | `Completed` |

## محدودیت‌های فعلی API برای پیاده‌سازی پنل

- Handler ثبت‌نام در حال حاضر نقش `User` را به کاربر تازه‌ثبت‌نام‌شده اختصاص نمی‌دهد؛ بنابراین ممکن است `roles` خالی باشد.
- دریافت فهرست و جزئیات سفارش از مسیرهای `/api/Order/user` و `/api/Order/{orderId}` فقط برای کاربر واردشده فعال است؛ مسیر قبلی `/api/Order/user/{userId}` دیگر استفاده نمی‌شود.
- مسیر اتصال سبد نشست به حساب کاربر نیازمند Bearer token است و کاربر از توکن تعیین می‌شود؛ `userId` ارسالی در بدنه مبنای مالکیت نیست.
- برخی مسیرهای دیگر سبد و سفارش، از جمله ساخت سبد/سفارش، افزودن قلم و شروع پرداخت، هنوز احراز هویت یا بررسی مالکیت کامل ندارند و برای استفاده امن چندکاربره نیازمند محدودسازی سمت بک‌اند هستند.
- مسیرهای مدیریت نشانی و انتخاب نشانی سفارش احراز هویت دارند.

## منابع پیاده‌سازی

- [Identity endpoints](./src/Modules/Identity/Identity.Presentation/Endpoints)
- [Order endpoints](./src/Modules/Order/Modules.Order.Presentation/Endpoints)
- [Order DTOs](./src/Modules/Order/Modules.Order.Application.Contract/DTOs)
- [Payment callback](./src/Modules/Payment/Modules.Payment.Presentation/Endpoints/Payments/Read/GetPaymentByIdEndpoint.cs)
