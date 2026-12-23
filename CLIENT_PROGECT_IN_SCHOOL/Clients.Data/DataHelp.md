# Dapper Overview

Dapper bridges the gap between SQL and objects:

- **SQL to Objects**: It takes SQL results and converts them into C# objects for easy handling.
- **Objects to SQL**: It takes objects and maps their properties to SQL parameters for executing queries.
- **Simplified Interactions**: It simplifies database interactions without hiding the SQL logic, making it powerful yet lightweight.

In short, Dapper is a fast and flexible data access library that helps you map between SQL and objects seamlessly!



### Translation and Expansion in English:

Executes SQL queries and maps the results to C# objects. 

One of its key features is the `SplitOn` parameter, which helps split the results of a SQL query into different objects. 

When a query joins multiple tables, Dapper uses the column specified in `SplitOn` to divide the result set rows, 

mapping each segment to its specific object type—such as `Client`, `City`, or others.

The `map` function then takes these SQL results and maps them into fully formed C# objects.

Essentially, you define the types of objects you want (e.g., `Client` and `City`)

and how they should be connected (e.g., linking a `City` object to a `Client` object’s property).

Dapper handles everything else:
it executes the SQL query, splits the results as instructed, and maps them to the specified types.

This makes it an efficient and straightforward tool for managing complex data relationships in your C# code with minimal effort.

---

## Table Overview

### Foreign Key Constraint

```sql
CONSTRAINT [FK_Client_City] FOREIGN KEY ([City]) REFERENCES [dbo].[Table_City] ([Id])
```

- **Constraint Name:** `[FK_Client_City]`
- **Purpose:** Creates a connection between the `City` field (the foreign key) in the current table (i.e., `table_client`) and the `Id` field in the `Table_City`.

---

## Files_Dal.cs Overview

### SQL Join Example

Below is a generic SQL join example used in the code:

```sql
SELECT ... FROM ChildTable
INNER JOIN ParentTable ON
    ChildTable.FK = ParentTable.PK
```

In our implementation, the join is executed as follows:

```sql
INNER JOIN Table_Client ON {TABLE_NAME}.[Client] = Table_Client.[Id]
```

---

## Detailed Explanation of Field Naming and Table Relationships

- **Field Naming Convention:**  
  Every field is prefixed with its table name. The exception is the foreign key field (`City`), which does not include the table name.

- **Main Table (Client_Table):**  
  For the main table, we use a constant to represent the table name, referred to as `NAME_TABLE`.

- **Child Table:**  
  In this scenario, the child table is `Client_Table`, referenced via the constant `NAME_TABLE`. This table contains the foreign key field (`City`).

- **Parent Table:**  
  The parent table in this context is `City_Table`. This table holds the value that represents the foreign key from the child table. The value is represented both by an identifier (`Id`) and by a name.

- **Foreign Key (FK):**  
  The foreign key in the child table is `City`.

- **Primary Key (PK):**  
  The primary key in the parent table is always named `Id` and is auto-incremented. This naming consistency is maintained across all tables.

- **Joining Tables:**  
  When performing an `INNER JOIN`, it is essential that every foreign key field in the child table (e.g., `City` in `Clients_Table`) matches an appropriate primary key (`Id`) in the parent table (`City_Table`).

---

## SQL Join Types

### INNER JOIN

- **Definition:**  
  Returns only records where there is a matching row in both tables.
  
- **Behavior:**  
  If a store has a null value for a category, that row will be excluded from the results.

### LEFT JOIN

- **Definition:**  
  Returns all records from the left table (e.g., `Table_Store`), regardless of whether there is a matching row in the joined table.
  
- **Behavior:**  
  If there is no matching category, the corresponding fields from the joined table (`Table_Category`) will be `null`.
  
- **Use Case:**  
  In cases where some category fields are null, a `LEFT JOIN` ensures that all records (stores) are returned.

---

```csharp
var clients = await Dal.QuerySql<Client>(
    sql, // The SQL query defined earlier.
    new Type[] { typeof(Client), typeof(City) }, // 'types' - An array of types (Client then City) representing the objects being passed.
    objects =>
    {
        // 'objects' => This is the mapping function.
        // Map each element of the objects array to its corresponding type.
        var client = (Client)objects[0]; // The first object is cast to Client.
        var city = (City)objects[1];     // The second object is cast to City.
        
        // After creating the variables for each parameter type, we link them:
        client.City = city; // Link the client's City property to the city object.
        
        // Finally, return the current client object after linking it to its foreign key property.
        return client;
    },
    splitOn: "Id" // 'splitOn' - Instructs Dapper where to split the result set into separate objects.
                  // Here, it always uses "Id" (the first column of each table) as the split marker.
);
```

