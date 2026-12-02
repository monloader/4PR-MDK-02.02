CREATE TABLE departments (
    id SERIAL PRIMARY KEY,
    name CHARACTER VARYING(50) NOT NULL UNIQUE
);

CREATE TABLE roles (
    id SERIAL PRIMARY KEY,
    name CHARACTER VARYING(50) NOT NULL UNIQUE
);

CREATE TABLE ticket_priorities (
    id SERIAL PRIMARY KEY,
    name CHARACTER VARYING NOT NULL UNIQUE 
);

CREATE TABLE ticket_statuses (
    id SERIAL PRIMARY KEY,
    name CHARACTER VARYING NOT NULL UNIQUE 
);

CREATE TABLE employees (
    id SERIAL PRIMARY KEY,
    fio CHARACTER VARYING(150) NOT NULL,
    role INTEGER REFERENCES roles(id),
    department INTEGER REFERENCES departments(id),
    is_deleted BOOLEAN DEFAULT FALSE NOT NULL
);

CREATE TABLE equipment (
    id SERIAL PRIMARY KEY,
    inventory_number CHARACTER VARYING(50) NOT NULL UNIQUE,
    name CHARACTER VARYING(150) NOT NULL,
    department INTEGER REFERENCES departments(id),
    is_deleted BOOLEAN DEFAULT FALSE NOT NULL
);

CREATE TABLE tickets (
    id SERIAL PRIMARY KEY,
    author INTEGER NOT NULL REFERENCES employees(id),
    equipment INTEGER REFERENCES equipment(id),
    title CHARACTER VARYING(200) NOT NULL CHECK (length(title) > 0), 
    description CHARACTER VARYING CHECK (length(description) <= 2000), 
    priority INTEGER NOT NULL REFERENCES ticket_priorities(id),
    status INTEGER NOT NULL REFERENCES ticket_statuses(id),
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL, 
    performer INTEGER REFERENCES employees(id)
);

CREATE TABLE ticket_status_history (
    id SERIAL PRIMARY KEY,
    ticket INTEGER NOT NULL REFERENCES tickets(id) ON DELETE CASCADE,
    first_status INTEGER NOT NULL REFERENCES ticket_statuses(id),
    last_status INTEGER NOT NULL REFERENCES ticket_statuses(id),
    date_changed TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL, 
    author_change INTEGER NOT NULL REFERENCES employees(id)
);

CREATE TABLE comments (
    id SERIAL PRIMARY KEY,
    ticket INTEGER NOT NULL REFERENCES tickets(id) ON DELETE CASCADE,
    author INTEGER NOT NULL REFERENCES employees(id),
    comment CHARACTER VARYING NOT NULL, 
    date_create TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL 
);

CREATE INDEX idx_tickets_status ON tickets(status);
CREATE INDEX idx_tickets_priority ON tickets(priority);
CREATE INDEX idx_tickets_created_at ON tickets(created_at);
CREATE INDEX idx_tickets_performer ON tickets(performer); 