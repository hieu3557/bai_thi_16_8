# Comic System - MongoDB Seed Data Import Script (PowerShell version)

# Set MongoDB connection parameters - adjust these as needed
$MONGO_HOST = "localhost"
$MONGO_PORT = "27017"
$MONGO_DB = "ComicSystem"

Write-Host "Comic System - MongoDB Seed Data Import Script" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""

# Verify MongoDB tools are available
try {
    $mongoVersion = mongosh --version
    $mongoimportVersion = mongoimport --version
    Write-Host "MongoDB tools detected." -ForegroundColor Green
} catch {
    Write-Host "ERROR: MongoDB tools (mongosh, mongoimport) not found in PATH." -ForegroundColor Red
    Write-Host "Please ensure MongoDB tools are installed and in your PATH." -ForegroundColor Red
    Write-Host "You can download them from: https://www.mongodb.com/try/download/database-tools" -ForegroundColor Red
    exit 1
}

# Drop existing database
Write-Host "Dropping existing database (if any)..." -ForegroundColor Yellow
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').dropDatabase()"
Write-Host ""

# Create collections
Write-Host "Creating collections..." -ForegroundColor Yellow
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').createCollection('Customers')"
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').createCollection('ComicBooks')"
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').createCollection('Rentals')"
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').createCollection('counters')"
Write-Host ""

# Import seed data
Write-Host "Importing seed data..." -ForegroundColor Yellow
mongoimport --host "$MONGO_HOST`:$MONGO_PORT" --db $MONGO_DB --collection Customers --file customers-seed.json --jsonArray
mongoimport --host "$MONGO_HOST`:$MONGO_PORT" --db $MONGO_DB --collection ComicBooks --file comic-books-seed.json --jsonArray
mongoimport --host "$MONGO_HOST`:$MONGO_PORT" --db $MONGO_DB --collection Rentals --file rentals-seed.json --jsonArray
mongoimport --host "$MONGO_HOST`:$MONGO_PORT" --db $MONGO_DB --collection counters --file counters-seed.json --jsonArray
Write-Host ""

# Create indexes
Write-Host "Creating indexes..." -ForegroundColor Yellow
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').Customers.createIndex({CustomerId: 1})"
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').ComicBooks.createIndex({ComicBookId: 1})"
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').Rentals.createIndex({RentalId: 1})"
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').Rentals.createIndex({RentalDate: 1})"
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').Rentals.createIndex({CustomerId: 1})"
Write-Host ""

# Verify data import
Write-Host "Verifying data import..." -ForegroundColor Yellow
Write-Host "Customers count: " -NoNewline
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').Customers.countDocuments({})"
Write-Host "ComicBooks count: " -NoNewline
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').ComicBooks.countDocuments({})"
Write-Host "Rentals count: " -NoNewline
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').Rentals.countDocuments({})"
Write-Host "Counters count: " -NoNewline
mongosh --host "$MONGO_HOST`:$MONGO_PORT" --eval "db.getSiblingDB('$MONGO_DB').counters.countDocuments({})"

Write-Host ""
Write-Host "Seed data import complete!" -ForegroundColor Green
Write-Host "You can now run your Comic System application with sample data." -ForegroundColor Green
Write-Host ""

Read-Host -Prompt "Press Enter to exit"