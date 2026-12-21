# ShebaHub — Freelancers & Open Jobs Service Marketplace

> A modern 3-tier C# (.NET Framework 4.8) Windows Forms & SQL Server marketplace connecting Customers with verified Freelancers & Service Agencies for instant service booking and open-job bidding.

**Course:** CSC 2210 — Object Oriented Programming 2

**Semester:** Fall 2026–2027 · **Section:** P · **Group:** 10

**Supervised by:** Dr. Md. Iftekharul Mobin

## Team Members

| SL | Name | ID | Share | Contribution | 
| ----- | ----- | ----- | ----- | ----- | 
| 01 | **TASNIM HASAN ADIB** | `25-63875-3` | **80%** | 3-Tier Backend (`Models`, `DAL`, `BLL`), 11-Table 3NF SQL Server Schema & Queries (`database/schema.sql`), Customer & Admin Dashboards, Checkout & Vector PDF Invoice, ER & Schema Diagrams | 
| 02 | **MST. NOWRIN JAHAN NUHA** | `23-54393-3` | **20%** | Authentication & Role Routing (`frmLogin`, `frmSignUp`), Super Admin Governance Console (`frmSuperAdminDashboard`), Form Validation & Error Handling, UI Navigation Diagram, Screenshots, `README.md` & Report Assembly | 

## Table of Contents

 1. [Case Study](#1-case-study)

 2. [Functional Requirements](#2-functional-requirements)

 3. [User Stories](#3-user-stories)

 4. [UI Navigation Diagram](#4-ui-navigation-diagram)

 5. [Database Design](#5-database-design)

 6. [SQL Queries](#6-sql-queries)

 7. [User Interface Design](#7-user-interface-design)

 8. [Technology Stack](#8-technology-stack)

 9. [How to Run](#9-how-to-run)

10. [Future Work](#10-future-work)

11. [Report](#11-report)

## 1. Case Study

In rapidly growing urban centers like Dhaka, households and small offices face constant difficulty finding reliable, transparent, and fairly priced technicians for everyday maintenance such as AC servicing, deep apartment cleaning, emergency plumbing, and electrical repairs. Today, customers rely on unverified word-of-mouth referrals or informal phone directories, leading to inconsistent pricing, missed appointments, and zero accountability when work quality falls short. Meanwhile, skilled independent freelancers and local service agencies struggle to reach steady clients without spending heavily on marketing, and they lack structured tools to manage daily booking slots, track earnings, or bid competitively on custom customer jobs.

**ShebaHub** solves this gap as a three-tier on-demand service marketplace modeled after Sheba.xyz, built on C# Windows Forms (.NET Framework 4.8) and Microsoft SQL Server. The platform connects three distinct actors through a unified `Users` table with role-based routing. **Super Admin** (the platform owner and developer control) governs platform integrity: approving or rejecting new service provider registrations, suspending low-rated providers whose average rating drops below 2.5 stars, managing master service categories, moderating abusive reviews, and monitoring platform-wide revenue and commissions. **Admin** (registered service business owners and independent freelancers) operates an isolated storefront within ShebaHub: listing fixed-price service packages, managing daily technician slot capacity with low-slot alerts, browsing customer-posted open jobs to submit competitive bids, launching time-bound percentage discount offers, and tracking net payouts after platform commission. **Customer** (the end user) browses and filters services by keyword, category, price range, Dhaka service area, and minimum rating; adds services to a shopping cart; checks out via bKash, Nagad, Card, or Cash on Service to receive a printable invoice; posts custom **Open Jobs** with a target budget so multiple freelancers can bid; and submits 1-to-5 star ratings and written reviews after completion.

Every core entity is uniquely identified and interrelated: one `Users` record owns one `ServiceProviders` profile (`1:1`); one `ServiceProviders` profile lists many `Services` (`1:N`) and submits many `JobBids` (`1:N`); one `Customer` posts many `OpenJobs` (`1:N`), places many `Orders` (`1:N`), and writes many `Reviews` (`1:N`). Because an order can contain multiple services and a service can appear in many orders, the `OrderItems` junction table resolves the many-to-many relationship cleanly in 3NF. Money flows from Customers through `Orders` at checkout; ShebaHub automatically deducts a configurable platform commission (default 10%) per transaction and credits the remaining net earnings to the respective `ServiceProviders` account.

## 2. Functional Requirements

### 2.1 Super Admin (Platform Owner / Dev Control)

1. Approve or reject newly registered Service Provider (`Admin`) accounts sitting in `Pending` status.

2. Suspend or reactivate Service Providers, particularly those flagged for poor ratings or policy violations.

3. View, search, and filter all platform users (`Admin` and `Customer`) in a unified `DataGridView`.

4. View platform-wide sales dashboard showing total orders, gross revenue, and 10% commission earned per provider.

5. Generate a Low-Rated Providers report listing all providers with `AVG(Rating) < 2.5`.

6. Create, edit, and deactivate master service categories (`Categories` CRUD).

7. Moderate and delete abusive or spam customer reviews.

### 2.2 Admin (Business Owner / Freelancer Service Provider)

1. Register a service business profile (`BusinessName`, `PrimaryCategoryId`, `ServiceArea`, `ContactPhone`, `Bio`).

2. Perform full CRUD (Create, Read, Update, Delete) on own `Services` via `DataGridView`, strictly isolated by logged-in `ProviderId`.

3. Monitor daily service slot capacity (`DailySlots`) with automatic low-slot alerts when `DailySlots < MinSlotsAlert`.

4. Browse customer `OpenJobs` by category and area, and submit competitive `JobBids` (`BidAmount`, `EstimatedHours`, `ProposalNote`).

5. View isolated sales and net earnings report (gross revenue minus platform commission).

6. Create time-bound promotional discount offers (`DiscountPercent`, `StartDate`, `EndDate`) on own services.

7. View read-only customer ratings and reviews on own services and update own profile/password.

### 2.3 Customer (End User)

1. Sign up and sign in using Email and Password with role-based landing routing.

2. Browse approved services across all providers and search by keyword.

3. Filter services using 4 `ComboBox` dropdowns: Category, Price Range, Dhaka Area, and Minimum Rating.

4. View detailed service descriptions, provider ratings, and customer reviews.

5. Post custom `OpenJobs` with budget range and preferred date, and compare/accept incoming `JobBids`.

6. Manage a persistent `Cart` (add service, update quantity, remove item, view live total).

7. Complete checkout (`bKash`, `Nagad`, `Card`, `CashOnService`) and generate a printable Invoice.

8. View past `Orders` and `OpenJobs` history, view active discount offers, submit 1–5 star `Reviews`, and update profile.

## 3. User Stories

* **As a Super Admin, I can approve or reject pending Service Provider registrations, so that only verified freelancers and agencies operate on ShebaHub.**

  *Details:* The Super Admin opens `frmManageProviders`, selects a `Pending` row in the `DataGridView`, and clicks **Approve** or **Reject**. A confirmation modal appears; on confirm, `ServiceProviders.Status` updates to `'Approved'` (or `'Suspended'`) and `Users.Status` updates accordingly.

* **As a Super Admin, I can view a Low-Rated Providers report (`< 2.5` stars), so that I can suspend underperforming providers.**

  *Details:* Opening `frmLowRatedReport` executes a `JOIN + GROUP BY + HAVING AVG(Rating) < 2.5` query and populates the `DataGridView`. Clicking **Suspend Provider** updates both `ServiceProviders` and `Users` status to `'Suspended'`.

* **As an Admin (Provider), I can add or update a service package, so that customers can discover and book my offerings.**

  *Details:* In `frmServiceCrud`, the provider enters `ServiceTitle`, selects `Category` from a `ComboBox`, and inputs `BasePrice` and `DailySlots`. Validation ensures `ServiceTitle` is non-empty and `BasePrice > 0`; otherwise a red error label appears and **Save** stays disabled. On valid save, the row is inserted with the logged-in `ProviderId` and the `DataGridView` refreshes.

* **As an Admin (Provider), I can bid on customer-posted Open Jobs, so that I can win custom service contracts.**

  *Details:* In `frmOpenJobsBid`, the provider filters open jobs by category/area, clicks **Submit Bid**, and enters `BidAmount`, `EstimatedHours`, and `ProposalNote` in the modal. Validation checks `BidAmount > 0`; on submit, a new row is inserted into `JobBids`.

* **As a Customer, I can search and filter services using dropdowns, so that I can quickly find an available provider in my area.**

  *Details:* On `frmCustomerHome`, the customer types a keyword and selects `Category`, `Price Range`, `Area`, and `Min Rating` `ComboBox` filters. Clicking **Filter** queries approved services where `DailySlots > 0` and refreshes the service cards.

* **As a Customer, I can post an Open Job and accept the best freelancer bid, so that I get custom work done within my budget.**

  *Details:* In `frmPostOpenJob`, the customer enters job title, description, area, `BudgetMin`, `BudgetMax`, and `PreferredDate`. Validation ensures `BudgetMax >= BudgetMin`. Once providers submit bids, the customer clicks **Accept Bid**, updating `JobBids.BidStatus = 'Accepted'` and `OpenJobs.Status = 'Assigned'`.

* **As a Customer, I can check out my cart and print an invoice, so that I have a formal record of my booking and payment.**

  *Details:* From `frmCustomerCart`, clicking **Proceed to Checkout** opens `frmCheckout`. Selecting a payment method and clicking **Confirm & Pay** runs a SQL transaction inserting into `Orders` and `OrderItems`, decrementing `Services.DailySlots`, clearing `Cart`, and opening the Printable Invoice modal.

## 4. UI Navigation Diagram

![UI Navigation Diagram](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/ui-navigation-diagram.jpeg)

The application launches at `frmLogin` (with bidirectional navigation to `frmSignUp` and an error modal on invalid credentials). Upon valid login, the **Check UserType** decision node routes the user into one of three color-coded workspaces: **Super Admin Dashboard** (Red), **Admin/Provider Dashboard** (Amber), or **Customer Home** (Emerald). Every child form supports `[Push]` / `[Back]` navigation, modal dialogs are denoted with dashed borders, and every dashboard includes a `[Logout -> Reset]` path back to `frmLogin`.

## 5. Database Design

### 5.1 SQL Schema Diagram

![SQL Schema Diagram](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/sql-schema-diagram.jpeg)

### 5.2 ER Diagram (Bonus)

![ER Diagram](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/er-diagram.jpeg)

### 5.3 Table Descriptions

| Table | Primary Key | Foreign Keys | Purpose | 
| ----- | ----- | ----- | ----- | 
| `Users` | `UserId` | — | Stores `SuperAdmin`, `Admin`, and `Customer` accounts | 
| `Categories` | `CategoryId` | — | Master list of service categories | 
| `ServiceProviders` | `ProviderId` | `OwnerId → Users`, `PrimaryCategoryId → Categories` | Business owner / freelancer agency profile | 
| `Services` | `ServiceId` | `ProviderId → ServiceProviders`, `CategoryId → Categories` | Fixed-price service listings & daily slot capacity | 
| `OpenJobs` | `JobId` | `CustomerId → Users`, `CategoryId → Categories` | Customer-posted custom open jobs | 
| `JobBids` | `BidId` | `JobId → OpenJobs`, `ProviderId → ServiceProviders` | Freelancer bids on open jobs | 
| `Cart` | `CartId` | `CustomerId → Users`, `ServiceId → Services` | Active customer booking basket | 
| `Orders` | `OrderId` | `CustomerId → Users` | Completed bookings, payment method & commission | 
| `OrderItems` | `OrderItemId` | `OrderId → Orders`, `ServiceId → Services`, `ProviderId → ServiceProviders` | Junction table resolving `Orders ↔ Services` (M:N) | 
| `Reviews` | `ReviewId` | `CustomerId → Users`, `ServiceId → Services`, `ProviderId → ServiceProviders` | 1–5 star ratings and customer comments | 
| `Offers` | `OfferId` | `ServiceId → Services` | Time-bound percentage discount promotions | 

### 5.4 Normalisation (3NF Justification)

* **1NF:** Every column holds atomic values (no comma-separated service lists or multi-valued attributes).

* **2NF:** All non-key attributes depend on the entire primary key; M:N relationships (`Orders ↔ Services` and `OpenJobs ↔ ServiceProviders`) are decomposed into `OrderItems` and `JobBids`.

* **3NF:** Zero transitive dependencies exist; category names live in `Categories`, provider details live in `ServiceProviders`, and user credentials live in `Users`.

## 6. SQL Queries

See [database/schema.sql](https://www.google.com/search?q=database%2Fschema.sql) for the complete runnable script containing `CREATE DATABASE`, all 11 `CREATE TABLE` statements, sample `INSERT` data, and all 13 feature-wise queries (including `JOIN`, `GROUP BY`, `HAVING`, `SUM`, `AVG`, `COUNT`, and transactional checkout).

## 7. User Interface Design

### 7.1 Login Form

![Login Form](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/01-login.jpeg)

### 7.2 Sign Up Form (Validation State)

![Sign Up Form](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/02-signup.jpeg)

### 7.3 Super Admin Dashboard

![Super Admin Dashboard](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/03-superadmin-dashboard.jpeg)

### 7.4 Super Admin — Manage Providers

![Super Admin Manage Providers](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/04-superadmin-manage-providers.jpeg)

### 7.5 Super Admin — Platform Sales & Commission Report

![Super Admin Sales and Commission](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/05-superadmin-sales-commission.jpeg)

### 7.6 Admin (Provider) Dashboard

![Admin Provider Dashboard](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/06-admin-dashboard.jpeg)

### 7.7 Admin — Service CRUD (Validation State)

![Admin Service CRUD](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/07-admin-service-crud.jpeg)

### 7.8 Admin — Open Jobs & Bidding Modal

![Admin Open Jobs and Bidding](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/08-admin-open-jobs.jpg)

### 7.9 Admin — Earnings & Promotional Offers

![Admin Earnings and Offers](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/09-admin-earnings-offers.jpg)

### 7.10 Customer — Home & Browse (Search + 4 Filters)

![Customer Home and Browse](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/10-customer-home-browse.jpg)


### 7.11 Customer — Post Open Job & Accept Bid

![Customer Post Open Job](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/11-customer-post-open-job.jpg)


### 7.12 Customer — Service Details & Reviews

![Customer Service Details and Reviews](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/12-customer-service-details-reviews.jpg)

### 7.13 Customer — Shopping Cart

![Customer Cart](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/13-customer-cart.jpg)


### 7.14 Customer — Checkout & Printable Invoice

![Customer Checkout and Invoice](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/14-customer-checkout-invoice.jpg)


## 8. Technology Stack

* **Language & Framework:** C# (.NET Framework 4.8), Windows Forms (WinForms) with Modern Flat UI (`Guna.UI2` / custom flat controls)

* **Architecture:** 3-Tier OOP Architecture (`Models`, `DAL` with `DbConnection` class, `BLL`, `UI`) applying Encapsulation, Inheritance, Polymorphism, and Abstraction

* **Database:** Microsoft SQL Server Express (T-SQL)

* **IDE:** Visual Studio 2022 Community

## 9. How to Run

1. Execute `database/schema.sql` in SQL Server Management Studio (SSMS) to create `ShebaHubDB`, all 11 tables, and seed data.

2. Open `ShebaHub.sln` in Visual Studio 2022, update the connection string in `App.config`, and press `F5` to launch `frmLogin`.

## 10. Future Work

* Real-time bKash/Nagad payment gateway API integration and SMS OTP verification.

* Live GPS technician tracking and automated PDF invoice email dispatch.

## 11. Report

[Download the full PDF report](https://github.com/tasnim-hasan-adib/ShebaHub-OOP2/blob/main/ShebaHubProjectReportFinal.pdf)
