CREATE TABLE users (
    id             SERIAL PRIMARY KEY,
    username       VARCHAR(50)  NOT NULL UNIQUE,
    password_hash  VARCHAR(255) NOT NULL,
    email          VARCHAR(255),
    favorite_genre VARCHAR(50),
    created_at     TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE TABLE tokens (
    token      VARCHAR(255) PRIMARY KEY,
    user_id    INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE TABLE media_entries (
    id              SERIAL PRIMARY KEY,
    title           VARCHAR(255) NOT NULL,
    description     TEXT,
    media_type      VARCHAR(20)  NOT NULL CHECK (media_type IN ('movie', 'series', 'game')),
    release_year    INT,
    genres          TEXT[] NOT NULL DEFAULT '{}',
    age_restriction INT,
    creator_id      INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    created_at      TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE TABLE ratings (
    id                SERIAL PRIMARY KEY,
    media_id          INT NOT NULL REFERENCES media_entries(id) ON DELETE CASCADE,
    user_id           INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    stars             INT NOT NULL CHECK (stars BETWEEN 1 AND 5),
    comment           TEXT,
    comment_confirmed BOOLEAN NOT NULL DEFAULT FALSE,
    created_at        TIMESTAMP NOT NULL DEFAULT NOW(),
    UNIQUE (media_id, user_id)
);