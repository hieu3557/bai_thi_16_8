# Comic System - Seed Data

This folder contains seed data for the Comic System MongoDB database. The data provides a starting point for testing and development with realistic sample data.

## Contents

- **comic-books-seed.json**: 10 sample comic books with titles, authors, and prices
- **customers-seed.json**: 5 sample customers with registration dates
- **rentals-seed.json**: 4 sample rentals with their rental details
- **counters-seed.json**: Counter values for auto-incrementing IDs
- **import-seed-data.bat**: Windows batch script to import the data
- **Import-SeedData.ps1**: PowerShell script to import the data (alternative method)

## Prerequisites

1. MongoDB Server installed and running
2. MongoDB Command Line Tools installed:
   - mongosh (MongoDB Shell)
   - mongoimport

If you don't have the MongoDB tools installed, you can download them from:
https://www.mongodb.com/try/download/database-tools

## Importing Seed Data Using the Scripts

### Option 1: Using the Batch File (Windows)

1. Open a Command Prompt in the seed data directory.
2. Run the batch file:
   ```
   import-seed-data.bat
   ```
3. The script will drop any existing ComicSystem database, create new collections, import the data, and create indexes.

### Option 2: Using the PowerShell Script (Windows)

1. Open PowerShell in the seed data directory.
2. You may need to adjust PowerShell execution policy:
   ```powershell
   Set-ExecutionPolicy -ExecutionPolicy Bypass -Scope Process
   ```
3. Run the PowerShell script:
   ```powershell
   .\Import-SeedData.ps1
   ```

## Importing Seed Data Manually (Any OS)

If the scripts don't work for you, you can import the data manually:

1. Open a terminal/command prompt.
2. Drop the existing database (optional):
   ```
   mongosh --eval "db.getSiblingDB('ComicSystem').dropDatabase()"
   ```
3. Import each collection:
   ```
   mongoimport --db ComicSystem --collection Customers --file customers-seed.json --jsonArray
   mongoimport --db ComicSystem --collection ComicBooks --file comic-books-seed.json --jsonArray
   mongoimport --db ComicSystem --collection Rentals --file rentals-seed.json --jsonArray
   mongoimport --db ComicSystem --collection counters --file counters-seed.json --jsonArray
   ```
4. Create indexes:
   ```
   mongosh --eval "db.getSiblingDB('ComicSystem').Customers.createIndex({CustomerId: 1})"
   mongosh --eval "db.getSiblingDB('ComicSystem').ComicBooks.createIndex({ComicBookId: 1})"
   mongosh --eval "db.getSiblingDB('ComicSystem').Rentals.createIndex({RentalId: 1})"
   mongosh --eval "db.getSiblingDB('ComicSystem').Rentals.createIndex({RentalDate: 1})"
   mongosh --eval "db.getSiblingDB('ComicSystem').Rentals.createIndex({CustomerId: 1})"
   ```

## Using MongoDB Compass

If you prefer using MongoDB Compass (GUI tool) instead of command-line tools:

1. Open MongoDB Compass and connect to your MongoDB server.
2. Create a new database named "ComicSystem".
3. Create the collections: "Customers", "ComicBooks", "Rentals", and "counters".
4. For each collection:
   - Click on the collection name
   - Click "Add Data" > "Import File"
   - Select the corresponding JSON file (e.g., customers-seed.json for the Customers collection)
   - Choose "JSON" format and make sure "Toggle Jsonarray" is enabled
   - Click "Import"

## Data Overview

- **Comic Books**: 10 popular comics with varying prices
- **Customers**: 5 customers with registration dates in October 2023
- **Rentals**: 4 sample rentals with different statuses, dates, and items
- **Counters**: Sequence values set to continue from the seed data

## Customizing the Seed Data

Feel free to modify the JSON files to add more data or change the existing data. Just make sure to:

1. Keep the MongoDB document format (with `_id` as ObjectId)
2. Maintain the relationships between documents (e.g., CustomerId in Rentals should reference an existing Customer)
3. Update the counter values in counters-seed.json if you add more records

## Troubleshooting

- If you get "command not found" errors, make sure MongoDB tools are installed and in your PATH.
- If you get connection errors, verify MongoDB is running and check the connection parameters in the scripts.
- If you have permission issues, try running the scripts with administrative privileges.
