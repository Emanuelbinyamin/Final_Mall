## Overview

This explains my `SessionStorageService` in a Blazor app—why I made it and how it works in `Home.razor` for login and startup.

---

## SessionStorageService

### Why I Made It

I wanted to save user info (email, role) on the client-side so the app remembers the user after a refresh. Session storage works well because it’s:
- Temporary (lasts until the tab closes).
- Safe (tied to the site).
- Easy to use with Blazor.

This service makes it simple to manage.

---

### Methods

1. **`SetItemAsync(key, value)`**
   - Saves a value (e.g., email) to a key.
   - Used after login.
   - Example: `SetItemAsync("userEmail", "john@example.com")`

2. **`GetItemAsync(key)`**
   - Gets a value by key.
   - Used to check if a user is logged in.
   - Example: `GetItemAsync("userEmail")`

3. **`RemoveItemAsync(key)`**
   - Deletes a key-value pair.
   - Used for logout.
   - Example: `RemoveItemAsync("userEmail")`

---

## In `Home.razor`

### Login
- After valid login:
  - Save email and role to `UserStateService` and session storage.
  - Go to a new page.

**Code:**
```csharp
if (valid login)
{
    UserStateService.Email = email;
    UserStateService.Role = role;
    await SessionStorageService.SetItemAsync("userEmail", email);
    await SessionStorageService.SetItemAsync("userRole", role);
    Navigation.NavigateTo("/managerHome");
}
```

### Startup (`OnAfterRenderAsync`)
- On load:
  - Check `UserStateService`.
  - If empty, grab email and role from session storage.
  - Show a welcome message.

**Code:**
```csharp
if (!UserStateService.IsLoggedIn)
{
    var email = await SessionStorageService.GetItemAsync("userEmail");
    var role = await SessionStorageService.GetItemAsync("userRole");
    if (email != null && role != null)
    {
        UserStateService.Email = email;
        UserStateService.Role = role;
    }
}
```

---

Let me explain the `OnAfterRenderAsync` method in the `Home.razor` component of a Blazor app—how it works, its implementation, and when it runs. This method is a crucial part of the component lifecycle, and I’ll break it down step by step so you can understand its purpose and functionality clearly.

---

## What is `OnAfterRenderAsync`?

`OnAfterRenderAsync` is a lifecycle method in Blazor that runs **after a component has finished rendering** to the DOM (Document Object Model). It’s an asynchronous method, meaning it can handle tasks that take time, like fetching data or interacting with browser features (e.g., session storage or JavaScript interop). In the `Home.razor` component, it’s used to initialize the app on startup—such as checking if a user is logged in and setting up a personalized welcome message.

---

## Why Use `OnAfterRenderAsync`?

This method is ideal for tasks that need to happen **after the page is fully loaded** in the browser. Here’s why it’s useful in `Home.razor`:

- **Restores user session:** If the user refreshes the page, it retrieves login info (like email and role) from session storage so they don’t have to log in again.
- **Personalizes the UI:** It sets a custom welcome message based on the user’s role (e.g., client or manager).
- **Browser interaction:** It’s safe to access browser features like session storage or JavaScript after rendering, which isn’t guaranteed in earlier lifecycle methods like `OnInitializedAsync`.

The `firstRender` parameter ensures that this initialization logic only runs once—on the first render—making it efficient and preventing unnecessary re-execution during component updates.

---

## How It Works

Let’s walk through how `OnAfterRenderAsync` is implemented in `Home.razor`. Here’s a detailed explanation of each step:

### 1. **Check if It’s the First Render**
The method takes a boolean parameter, `firstRender`, which is `true` only when the component is rendered for the first time. This check ensures that the initialization logic doesn’t run repeatedly every time the component re-renders (e.g., due to state changes).

```csharp
if (firstRender)
{
    // Initialization logic goes here
}
```

### 2. **Check if the User is Already Logged In**
The app uses a `UserStateService` to track the logged-in user’s details (email and role). If `UserStateService.IsLoggedIn` is `true`, the user’s info is already set, and no further action is needed. If it’s `false`, the method checks session storage to restore the session.

```csharp
if (!UserStateService.IsLoggedIn)
{
    // Check session storage for user info
}
```

### 3. **Retrieve Email and Role from Session Storage**
If the user isn’t logged in yet, the method uses `SessionStorageService` to fetch the `"userEmail"` and `"userRole"` from session storage. These values were saved there during login (more on that later). If both are found and valid, they’re set in `UserStateService`.

```csharp
var email = await SessionStorageService.GetItemAsync("userEmail");
var roleString = await SessionStorageService.GetItemAsync("userRole");

if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(roleString) && Enum.TryParse<UserRole>(roleString, out var role))
{
    UserStateService.Email = email;
    UserStateService.Role = role;
}
```

- `GetItemAsync`: Retrieves a value from session storage by key.
- `Enum.TryParse`: Converts the role string (e.g., "Client" or "Manager") into an enum value (`UserRole`).

### 4. **Set a Personalized Welcome Message**
If the user is logged in (either from `UserStateService` or restored from session storage), the method fetches their details and sets a welcome message based on their role:
- **Client:** Fetches the client’s name from `ClientService`.
- **Manager:** Fetches the manager’s name from `ManagerService`.

```csharp
if (UserStateService.IsLoggedIn)
{
    Email = UserStateService.Email;
    var role = UserStateService.Role.Value;

    if (role == UserRole.Client)
    {
        curClient = await ClientService.GetByEmail(Email);
        welcomeMessage = $"Welcome {curClient.Name}, To ";
    }
    else if (role == UserRole.Manager)
 반복
        curManager = await ManagerService.GetByEmail(Email);
        welcomeMessage = $"Hey! Manager: {curManager.Name}, From ";
    }
}
```

### 5. **Update the UI**
Finally, `StateHasChanged()` is called to refresh the UI and display the welcome message.

```csharp
StateHasChanged();
```

---

## Full Implementation

Here’s the complete `OnAfterRenderAsync` method from `Home.razor` with explanatory comments:

```csharp
protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if (firstRender)  // Only run on the first render
    {
        if (!UserStateService.IsLoggedIn)  // If user isn’t already set
        {
            // Get email and role from session storage
            var email = await SessionStorageService.GetItemAsync("userEmail");
            var roleString = await SessionStorageService.GetItemAsync("userRole");

            // If both exist and role is valid, update UserStateService
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(roleString) && Enum.TryParse<UserRole>(roleString, out var role))
            {
                UserStateService.Email = email;
                UserStateService.Role = role;
            }
        }

        // If user is logged in, set welcome message
        if (UserStateService.IsLoggedIn)
        {
            Email = UserStateService.Email;
            var role = UserStateService.Role.Value;

            if (role == UserRole.Client)
            {
                curClient = await ClientService.GetByEmail(Email);
                welcomeMessage = $"Welcome {curClient.Name}, To ";
            }
            else if (role == UserRole.Manager)
            {
                curManager = await ManagerService.GetByEmail(Email);
                welcomeMessage = $"Hey! Manager: {curManager.Name}, From ";
            }
        }

        StateHasChanged();  // Refresh the UI
    }
}
```

---

## When Does It Run?

`OnAfterRenderAsync` runs:
- **On page load:** When the user first visits the `Home.razor` page or refreshes it.
- **After rendering:** Specifically, after the component’s HTML has been rendered to the DOM, ensuring that browser features like session storage are accessible.

It only executes the initialization logic **on the first render** (when `firstRender` is `true`). Subsequent re-renders (e.g., due to button clicks or state updates) skip the code inside the `if (firstRender)` block.

---

## How It Ties to Login

To fully understand `OnAfterRenderAsync`, note how it works with the login process. When a user logs in, their email and role are saved to session storage:

```csharp
if (valid login)
{
    UserStateService.Email = email;
    UserStateService.Role = role;
    await SessionStorageService.SetItemAsync("userEmail", email);
    await SessionStorageService.SetItemAsync("userRole", role.ToString());
    Navigation.NavigateTo("/managerHome");
}
```

If the page refreshes, `OnAfterRenderAsync` restores this info from session storage, ensuring a seamless experience.

---

## Why It’s Important

- **Session persistence:** Keeps the user logged in across refreshes without requiring server-side checks.
- **Efficiency:** Runs only once on load, avoiding performance overhead.
- **User experience:** Displays a tailored welcome message, making the app feel personalized.

---

## Summary

- **What:** `OnAfterRenderAsync` is a Blazor lifecycle method that runs after rendering.
- **How:** It checks session storage to restore the user session and sets a welcome message.
- **When:** On the first render after the page loads or refreshes.
- **Why:** To initialize the app efficiently and enhance the user experience.

This method is like the app’s greeter—it wakes up when the page loads, checks who’s there, and rolls out the welcome mat!