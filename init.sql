-- Connect to the newly created database
\c users_db;

-- Create the Users table if it doesn't exist
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Email" VARCHAR(150) NOT NULL UNIQUE,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Insert 5 seed/test users so the DB starts with data
INSERT INTO "Users" ("Name", "Email", "CreatedAt")
VALUES 
    ('Alice Smith', 'alice.smith@example.com', CURRENT_TIMESTAMP),
    ('Bob Jones', 'bob.jones@example.com', CURRENT_TIMESTAMP),
    ('Charlie Brown', 'charlie.brown@example.com', CURRENT_TIMESTAMP),
    ('Diana Prince', 'diana.prince@example.com', CURRENT_TIMESTAMP),
    ('Evan Wright', 'evan.wright@example.com', CURRENT_TIMESTAMP)
ON CONFLICT ("Email") DO NOTHING;