# Service (Category) Overview

### Class and Constructor
- **Class Definition**: `public class CategoryService`
  - This defines the `CategoryService` class which will handle HTTP requests related to categories.

- **HttpClient Attribute**: `private readonly HttpClient _httpClient;`
  - An attribute of type `HttpClient` is used to make HTTP requests.

- **Constructor**: `public CategoryService(HttpClient httpClient)`
  - Accepts an `HttpClient` parameter and assigns it to the `_httpClient` attribute.

- **Task**: All our references to the API should be asynchronous.

- **Service URL**: `const string URL = "https://localhost:7160/api/Category";`
  - The URL of the API service is defined as a constant.
  - This is the base URL for the API service.
  - `Category` - The name of the controller in the API service.
  - If it was a different name, the URL would be different.

### Methods

- **Create Method**: `public async Task<bool> Create(Category curCategory)`
  - **Purpose**: Sends a POST request to the API to create a new category.
  - **Steps**:
    - Serializes the `curCategory` object to JSON.
    - Sends the JSON data to the API using a POST request.
    - Checks if the response is successful and logs any errors.

- **Read Method**: `public async Task<List<Category>?> Read()`
  - **Purpose**: Sends a GET request to the API to retrieve a list of categories.
  - **Steps**:
    - Sends a GET request to the API.
    - Ensures the response is successful.
    - Reads the response as a JSON string.
    - **Processing**: Reads the response as a JSON string and deserializes it into a list of Manager objects.
      - Uses `JsonSerializerOptions` with `PropertyNamingPolicy` set to `CamelCase` for proper deserialization.

- **Update Method**: `public async Task<bool> Update(Category curCategory)`
  - **Purpose**: Sends a PUT request to the API to update an existing category.
  - **Steps**:
    - Serializes the `curCategory` object to JSON.
    - Sends the JSON data `content` to the API using a PUT request, including the category ID in the URL.
    - Checks if the response is successful and logs any errors.

- **Delete Method**: `public async Task<bool> Delete(int id)`
  - **Purpose**: Sends a DELETE request to the API to delete a category by ID.
  - **Steps**:
    - Sends a DELETE request to the API with the category ID in the URL.
    - Checks if the response is successful and logs any errors.

