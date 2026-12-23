# Validation Attributes README

## 1. DateWithinYearsAttribute ⏳

- **Purpose:**  
  Ensure the date difference between two properties doesn’t exceed a set number of years.

- **Logic:**  
  - **Retrieve Comparison Date:** Use reflection to get the date from the specified property.
  - **Calculate Difference:** Determine the difference in days between the given date and the comparison date.
  - **Convert Years to Days:** Approximate maximum allowed period as `maxYears * 365`.
  - **Validation:**  
    - If the difference exceeds the limit, return an error.
    - Otherwise, the date is valid.

---

## 2. DateNotInPastAttribute 🚫⏰

- **Purpose:**  
  Prevent new orders from having a date in the past.

- **Logic:**  
  - **Existing Order Check:**  
    - If the order's `Id > 0` (existing record), skip validation.
  - **For New Orders:**  
    - Compare the provided date with today’s date (`DateTime.Now.Date`).
    - Return an error if the date is earlier than today.

---

## 3. DateAfterAttribute ⏩📆

- **Purpose:**  
  Ensure one date (e.g., an end date) comes after another (e.g., a start date).

- **Logic:**  
  - **Retrieve Comparison Date:**  
    - Use reflection to obtain the date from the specified property.
  - **Compare Dates:**  
    - Check that the current date is strictly after the comparison date.
    - If not (i.e., if it’s the same or before), return an error.

- **Implementation:**  
  ```csharp
  private readonly string _comparisonProperty; // It stores the name of another property in the model that you want to compare against (e.g., "StartDate").
  // It lets you specify which property to compare against when you apply the attribute, making it reusable across different models and properties.

  public DateAfterAttribute(string comparisonProperty)
  {
      // Store the name of the property to compare against
      _comparisonProperty = comparisonProperty;
  }