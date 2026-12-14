# Royal York Property Management Functional Requirements Map

This project is implemented in `C#` and `.NET 8` using `ASP.NET Core MVC`.

## Covered functional requirements

1. User registration and authentication
   Route: `/Login/SignUp`, `/Login/LogIn`, OTP verification flow

2. Role and authorization management
   Route: `/Operations/Roles`
   Roles represented: `Admin`, `Manager`, `Owner`, `Tenant`

3. Property asset profile management
   Route: `/Property/AddProperty`, `/Property/ShowOwnerPropertyList`, `/Property/PropertyDetails`

4. Property categorization
   Route: `/Property/PropertyTypeGetAll`
   Categories represented in the system: `Apartment`, `Villa`, `Home`, `Town House`, `Building`, `Office`

5. Document and media uploads for properties
   Route: `/Operations`
   Section: `Document and Media Uploads`
   Existing image upload is implemented in property creation.

6. Lease management workflow
   Route: `/Operations`
   Section: `Lease Workflow Management`
   Workflow stages shown: `Application Submitted`, `Verification`, `Contract Signature`

7. Search, filtering, and free/occupied monitoring
   Route: `/Home/Index`, `/Home/SearchBox`, `/Operations`
   Filters implemented: location, type, offer, min price, max price

8. Maintenance and repair request handling
   Route: `/Operations`
   Section: `Maintenance Ticket Moderation`

9. Ticket moderation and delegation to technicians
   Route: `/Operations`
   Tickets include assignment, priority, and status tracking.

10. Online rent payment management
    Route: `/Operations`
    Section: `Online Payment Management`

11. Automatic notifications
    Current project representation: lease, payment, and maintenance actions are modeled in the operations workflow.
    Suggested extension for testing phase: trigger notification assertions from Selenium based on status changes.

12. Analytics dashboard and financial reporting
    Route: `/Owner/Dashboard`, `/Operations`
    Metrics included: occupancy, collection health, resolution time, portfolio mix, monthly revenue
