@echo off
echo Comic System - MongoDB Seed Data Import Script
echo ==========================================
echo.

REM Set MongoDB connection parameters - adjust these as needed
set MONGO_HOST=localhost
set MONGO_PORT=27017
set MONGO_DB=ComicSystem

echo Dropping existing database (if any)...
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').dropDatabase()"
echo.

echo Creating collections...
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').createCollection('Customers')"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').createCollection('ComicBooks')"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').createCollection('Rentals')"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').createCollection('counters')"
echo.

echo Importing seed data...
mongoimport --host %MONGO_HOST%:%MONGO_PORT% --db %MONGO_DB% --collection Customers --file customers-seed.json --jsonArray
mongoimport --host %MONGO_HOST%:%MONGO_PORT% --db %MONGO_DB% --collection ComicBooks --file comic-books-seed.json --jsonArray
mongoimport --host %MONGO_HOST%:%MONGO_PORT% --db %MONGO_DB% --collection Rentals --file rentals-seed.json --jsonArray
mongoimport --host %MONGO_HOST%:%MONGO_PORT% --db %MONGO_DB% --collection counters --file counters-seed.json --jsonArray
echo.

echo Creating indexes...
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').Customers.createIndex({CustomerId: 1})"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').ComicBooks.createIndex({ComicBookId: 1})"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').Rentals.createIndex({RentalId: 1})"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').Rentals.createIndex({RentalDate: 1})"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').Rentals.createIndex({CustomerId: 1})"
echo.

echo Verifying data import...
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').Customers.countDocuments({})"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').ComicBooks.countDocuments({})"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').Rentals.countDocuments({})"
mongosh --host %MONGO_HOST%:%MONGO_PORT% --eval "db.getSiblingDB('%MONGO_DB%').counters.countDocuments({})"

echo.
echo Seed data import complete!
echo You can now run your Comic System application with sample data.
echo.
pause