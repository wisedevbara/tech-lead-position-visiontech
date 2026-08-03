--
-- PostgreSQL database dump
--

\restrict HU5TK5MH4tZfmBYAVMMjeqa4BTMNwzs05iQXz3SRcezkoWLeXHaduc4uN7512Sa

-- Dumped from database version 17.8 (Debian 17.8-1.pgdg13+1)
-- Dumped by pg_dump version 17.8 (Debian 17.8-1.pgdg13+1)

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: audit_trigger_func(); Type: FUNCTION; Schema: public; Owner: visiontech
--

CREATE FUNCTION public.audit_trigger_func() RETURNS trigger
    LANGUAGE plpgsql SECURITY DEFINER
    AS $$
    DECLARE
      changed TEXT[];
    BEGIN
      -- Compute which columns changed (UPDATE only)
      IF TG_OP = 'UPDATE' THEN
        SELECT array_agg(key) INTO changed
        FROM jsonb_each(row_to_json(NEW)::jsonb) n
        JOIN jsonb_each(row_to_json(OLD)::jsonb) o USING (key)
        WHERE n.value IS DISTINCT FROM o.value;
      END IF;

      INSERT INTO audit_log (
        table_name,
        operation,
        app_user_id,
        tenant_id,
        session_id,
        transaction_id,
        old_data,
        new_data,
        changed_fields
      ) VALUES (
        TG_TABLE_NAME,
        TG_OP,
        current_setting('app.current_user_id',   true),
        current_setting('app.current_tenant_id', true),
        current_setting('app.session_id',        true),
        nullif(current_setting('app.transaction_id', true), '')::uuid,
        CASE WHEN TG_OP = 'UPDATE' THEN row_to_json(OLD)::jsonb END,
        row_to_json(NEW)::jsonb,
        changed
      );

      RETURN NEW;
    END;
    $$;


ALTER FUNCTION public.audit_trigger_func() OWNER TO visiontech;

--
-- Name: enforce_append_only(); Type: FUNCTION; Schema: public; Owner: visiontech
--

CREATE FUNCTION public.enforce_append_only() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
    BEGIN
      RAISE EXCEPTION 'Table % is append-only — % is not permitted',
        TG_TABLE_NAME, TG_OP;
    END;
    $$;


ALTER FUNCTION public.enforce_append_only() OWNER TO visiontech;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: __EFMigrationsHistory; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public."__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL
);


ALTER TABLE public."__EFMigrationsHistory" OWNER TO visiontech;

--
-- Name: app_users; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.app_users (
    id uuid NOT NULL,
    username character varying(50) NOT NULL,
    email character varying(255) NOT NULL,
    first_name character varying(100),
    last_name character varying(100),
    avatar_url character varying(500),
    status text DEFAULT 'Active'::text NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone,
    deleted_at timestamp with time zone
);


ALTER TABLE public.app_users OWNER TO visiontech;

--
-- Name: audit_log; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.audit_log (
    id bigint NOT NULL,
    changed_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    table_name text NOT NULL,
    operation text NOT NULL,
    app_user_id text,
    tenant_id text,
    session_id text,
    transaction_id uuid,
    db_user text DEFAULT SESSION_USER NOT NULL,
    ip_addr inet DEFAULT inet_client_addr(),
    app_name text DEFAULT current_setting('application_name'::text, true),
    old_data jsonb,
    new_data jsonb,
    changed_fields text[],
    CONSTRAINT chk_audit_log_operation CHECK ((operation = ANY (ARRAY['INSERT'::text, 'UPDATE'::text])))
);


ALTER TABLE public.audit_log OWNER TO visiontech;

--
-- Name: audit_log_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.audit_log_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.audit_log_id_seq OWNER TO visiontech;

--
-- Name: audit_log_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.audit_log_id_seq OWNED BY public.audit_log.id;


--
-- Name: award; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.award (
    code character varying(255) NOT NULL,
    name character varying(255)
);


ALTER TABLE public.award OWNER TO visiontech;

--
-- Name: country; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.country (
    id integer NOT NULL,
    name character varying(255),
    code character varying(255),
    icc character varying(255),
    updated timestamp with time zone
);


ALTER TABLE public.country OWNER TO visiontech;

--
-- Name: country_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.country_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.country_id_seq OWNER TO visiontech;

--
-- Name: country_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.country_id_seq OWNED BY public.country.id;


--
-- Name: fga_config; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.fga_config (
    id integer NOT NULL,
    store_id character varying(64) NOT NULL,
    auth_model_id character varying(64) NOT NULL,
    label character varying(80) DEFAULT 'default'::character varying NOT NULL,
    api_url character varying(255) DEFAULT 'http://127.0.0.1:8080'::character varying NOT NULL,
    is_active boolean DEFAULT true NOT NULL,
    created_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    updated_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL
);


ALTER TABLE public.fga_config OWNER TO visiontech;

--
-- Name: fga_config_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.fga_config_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.fga_config_id_seq OWNER TO visiontech;

--
-- Name: fga_config_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.fga_config_id_seq OWNED BY public.fga_config.id;


--
-- Name: hard_delete_log; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.hard_delete_log (
    id bigint NOT NULL,
    deleted_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    table_name text NOT NULL,
    record_id text NOT NULL,
    deleted_by text NOT NULL,
    reason text NOT NULL,
    deleted_data jsonb NOT NULL
);


ALTER TABLE public.hard_delete_log OWNER TO visiontech;

--
-- Name: hard_delete_log_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.hard_delete_log_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.hard_delete_log_id_seq OWNER TO visiontech;

--
-- Name: hard_delete_log_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.hard_delete_log_id_seq OWNED BY public.hard_delete_log.id;


--
-- Name: knex_migrations; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.knex_migrations (
    id integer NOT NULL,
    name character varying(255),
    batch integer,
    migration_time timestamp with time zone
);


ALTER TABLE public.knex_migrations OWNER TO visiontech;

--
-- Name: knex_migrations_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.knex_migrations_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.knex_migrations_id_seq OWNER TO visiontech;

--
-- Name: knex_migrations_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.knex_migrations_id_seq OWNED BY public.knex_migrations.id;


--
-- Name: knex_migrations_lock; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.knex_migrations_lock (
    index integer NOT NULL,
    is_locked integer
);


ALTER TABLE public.knex_migrations_lock OWNER TO visiontech;

--
-- Name: knex_migrations_lock_index_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.knex_migrations_lock_index_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.knex_migrations_lock_index_seq OWNER TO visiontech;

--
-- Name: knex_migrations_lock_index_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.knex_migrations_lock_index_seq OWNED BY public.knex_migrations_lock.index;


--
-- Name: messages; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.messages (
    id uuid NOT NULL,
    user_id uuid NOT NULL,
    content text NOT NULL,
    type text DEFAULT 'Text'::text NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone,
    reply_to_id uuid
);


ALTER TABLE public.messages OWNER TO visiontech;

--
-- Name: permissions; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.permissions (
    id integer NOT NULL,
    name character varying(100) NOT NULL,
    description character varying(255),
    created_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    updated_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL
);


ALTER TABLE public.permissions OWNER TO visiontech;

--
-- Name: permissions_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.permissions_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.permissions_id_seq OWNER TO visiontech;

--
-- Name: permissions_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.permissions_id_seq OWNED BY public.permissions.id;


--
-- Name: role_permissions; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.role_permissions (
    role_id integer NOT NULL,
    permission_id integer NOT NULL
);


ALTER TABLE public.role_permissions OWNER TO visiontech;

--
-- Name: roles; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.roles (
    id integer NOT NULL,
    tenant_id integer NOT NULL,
    name character varying(100) NOT NULL,
    description character varying(255),
    created_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    updated_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL
);


ALTER TABLE public.roles OWNER TO visiontech;

--
-- Name: roles_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.roles_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.roles_id_seq OWNER TO visiontech;

--
-- Name: roles_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.roles_id_seq OWNED BY public.roles.id;


--
-- Name: state; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.state (
    id integer NOT NULL,
    country_name character varying(255),
    code character varying(255),
    name character varying(255)
);


ALTER TABLE public.state OWNER TO visiontech;

--
-- Name: state_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.state_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.state_id_seq OWNER TO visiontech;

--
-- Name: state_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.state_id_seq OWNED BY public.state.id;


--
-- Name: student; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.student (
    id integer NOT NULL,
    "firstName" character varying(255),
    "lastName" character varying(255),
    avatar character varying(255) DEFAULT ''::character varying,
    kyc character varying(255) DEFAULT ''::character varying,
    awards character varying(255) DEFAULT ''::character varying,
    sex character varying(255),
    age integer,
    gpa numeric(8,2),
    "birthDate" date,
    "birthTime" time without time zone,
    country character varying(255),
    state character varying(255),
    "dateTimeTz" timestamp with time zone,
    secret character varying(255),
    remarks character varying(255),
    updated_by character varying(255),
    updated_at timestamp with time zone
);


ALTER TABLE public.student OWNER TO visiontech;

--
-- Name: student_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.student_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.student_id_seq OWNER TO visiontech;

--
-- Name: student_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.student_id_seq OWNED BY public.student.id;


--
-- Name: student_subject; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.student_subject (
    "studentId" integer,
    "subjectCode" character varying(255),
    "gradeFinal" character varying(255),
    "gradeDate" timestamp with time zone
);


ALTER TABLE public.student_subject OWNER TO visiontech;

--
-- Name: subject; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.subject (
    code character varying(255) NOT NULL,
    name character varying(255),
    "passingGrade" integer
);


ALTER TABLE public.subject OWNER TO visiontech;

--
-- Name: t4t_audit_logs; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.t4t_audit_logs (
    id integer NOT NULL,
    "user" character varying(255),
    "timestamp" timestamp with time zone,
    db_name character varying(255),
    table_name character varying(255),
    op character varying(255),
    where_cols character varying(255),
    where_vals character varying(255),
    cols_changed character varying(255),
    prev_values text,
    new_values text
);


ALTER TABLE public.t4t_audit_logs OWNER TO visiontech;

--
-- Name: COLUMN t4t_audit_logs.op; Type: COMMENT; Schema: public; Owner: visiontech
--

COMMENT ON COLUMN public.t4t_audit_logs.op IS 'READ, UPDATE, DELETE, INSERT';


--
-- Name: t4t_audit_logs_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.t4t_audit_logs_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.t4t_audit_logs_id_seq OWNER TO visiontech;

--
-- Name: t4t_audit_logs_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.t4t_audit_logs_id_seq OWNED BY public.t4t_audit_logs.id;


--
-- Name: tenants; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.tenants (
    id integer NOT NULL,
    name character varying(100) NOT NULL,
    slug character varying(100) NOT NULL,
    plan character varying(50),
    is_active boolean DEFAULT true NOT NULL,
    created_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    updated_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL
);


ALTER TABLE public.tenants OWNER TO visiontech;

--
-- Name: tenants_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.tenants_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.tenants_id_seq OWNER TO visiontech;

--
-- Name: tenants_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.tenants_id_seq OWNED BY public.tenants.id;


--
-- Name: user_tenant_roles; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.user_tenant_roles (
    user_id integer NOT NULL,
    tenant_id integer NOT NULL,
    role_id integer NOT NULL
);


ALTER TABLE public.user_tenant_roles OWNER TO visiontech;

--
-- Name: users; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.users (
    id integer NOT NULL,
    roles character varying(255),
    tenant_id integer,
    username character varying(255),
    email character varying(255) NOT NULL,
    "githubId" integer,
    password character varying(255),
    salt character varying(255),
    role character varying(255),
    "retryLimit" integer,
    "retryCount" integer,
    "retryReset" integer,
    "gaKey" character varying(32),
    "pnToken" character varying(255) DEFAULT ''::character varying,
    revoked character varying(255) DEFAULT ''::character varying,
    "refreshToken" character varying(255) DEFAULT ''::character varying,
    sms character varying(255),
    "smsLastSent" timestamp with time zone,
    "smsOtpPin" character varying(6),
    "smsVerified" integer,
    "telegramId" character varying(255),
    "telegramUsername" character varying(255)
);


ALTER TABLE public.users OWNER TO visiontech;

--
-- Name: COLUMN users."gaKey"; Type: COMMENT; Schema: public; Owner: visiontech
--

COMMENT ON COLUMN public.users."gaKey" IS 'Google Authenticator Key';


--
-- Name: users_id_seq; Type: SEQUENCE; Schema: public; Owner: visiontech
--

CREATE SEQUENCE public.users_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.users_id_seq OWNER TO visiontech;

--
-- Name: users_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: visiontech
--

ALTER SEQUENCE public.users_id_seq OWNED BY public.users.id;


--
-- Name: websocket_connections; Type: TABLE; Schema: public; Owner: visiontech
--

CREATE TABLE public.websocket_connections (
    connection_id text NOT NULL,
    user_id uuid NOT NULL,
    connected_at timestamp with time zone NOT NULL,
    last_active_at timestamp with time zone NOT NULL,
    is_connected boolean DEFAULT true NOT NULL
);


ALTER TABLE public.websocket_connections OWNER TO visiontech;

--
-- Name: audit_log id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.audit_log ALTER COLUMN id SET DEFAULT nextval('public.audit_log_id_seq'::regclass);


--
-- Name: country id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.country ALTER COLUMN id SET DEFAULT nextval('public.country_id_seq'::regclass);


--
-- Name: fga_config id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.fga_config ALTER COLUMN id SET DEFAULT nextval('public.fga_config_id_seq'::regclass);


--
-- Name: hard_delete_log id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.hard_delete_log ALTER COLUMN id SET DEFAULT nextval('public.hard_delete_log_id_seq'::regclass);


--
-- Name: knex_migrations id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.knex_migrations ALTER COLUMN id SET DEFAULT nextval('public.knex_migrations_id_seq'::regclass);


--
-- Name: knex_migrations_lock index; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.knex_migrations_lock ALTER COLUMN index SET DEFAULT nextval('public.knex_migrations_lock_index_seq'::regclass);


--
-- Name: permissions id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.permissions ALTER COLUMN id SET DEFAULT nextval('public.permissions_id_seq'::regclass);


--
-- Name: roles id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.roles ALTER COLUMN id SET DEFAULT nextval('public.roles_id_seq'::regclass);


--
-- Name: state id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.state ALTER COLUMN id SET DEFAULT nextval('public.state_id_seq'::regclass);


--
-- Name: student id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.student ALTER COLUMN id SET DEFAULT nextval('public.student_id_seq'::regclass);


--
-- Name: t4t_audit_logs id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.t4t_audit_logs ALTER COLUMN id SET DEFAULT nextval('public.t4t_audit_logs_id_seq'::regclass);


--
-- Name: tenants id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.tenants ALTER COLUMN id SET DEFAULT nextval('public.tenants_id_seq'::regclass);


--
-- Name: users id; Type: DEFAULT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.users ALTER COLUMN id SET DEFAULT nextval('public.users_id_seq'::regclass);


--
-- Data for Name: __EFMigrationsHistory; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public."__EFMigrationsHistory" ("MigrationId", "ProductVersion") FROM stdin;
\.


--
-- Data for Name: app_users; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.app_users (id, username, email, first_name, last_name, avatar_url, status, created_at, updated_at, deleted_at) FROM stdin;
00000000-0000-0000-0000-000000000001	test	test@visiontech.local	\N	\N	\N	Active	2026-08-03 11:11:39.118037+00	\N	\N
\.


--
-- Data for Name: audit_log; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.audit_log (id, changed_at, table_name, operation, app_user_id, tenant_id, session_id, transaction_id, db_user, ip_addr, app_name, old_data, new_data, changed_fields) FROM stdin;
1	2026-08-03 09:35:55.771026+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 1, "sms": "6596935500", "role": null, "salt": "e01558b4c60eef569f2db99e2ecf0ad5", "email": "test", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "f87649c47827bea88037b0413a5f19dc6bab7b4504591f8921ce2d489e5ab93a93e58a81ea93ef1235a1dbed48aae7e5c34a6ad434d1055fb71a4f8ba90dc9d7", "username": "test", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
2	2026-08-03 09:35:55.771026+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 2, "sms": "6596935500", "role": null, "salt": "e01558b4c60eef569f2db99e2ecf0ad5", "email": "ais-one", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGithub", "pnToken": "", "revoked": "", "githubId": 4284574, "password": "f87649c47827bea88037b0413a5f19dc6bab7b4504591f8921ce2d489e5ab93a93e58a81ea93ef1235a1dbed48aae7e5c34a6ad434d1055fb71a4f8ba90dc9d7", "username": "ais-one", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
3	2026-08-03 09:35:55.771026+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 3, "sms": "6596935500", "role": null, "salt": "e01558b4c60eef569f2db99e2ecf0ad5", "email": "aaronjxz", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGmail,TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "f87649c47827bea88037b0413a5f19dc6bab7b4504591f8921ce2d489e5ab93a93e58a81ea93ef1235a1dbed48aae7e5c34a6ad434d1055fb71a4f8ba90dc9d7", "username": "aaronjxz", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
4	2026-08-03 09:55:52.924591+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 1, "sms": "6596935500", "role": null, "salt": "addc613ae4a69a4569d5ee73167d5928", "email": "test", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "cb465c8f905e30f32591418aa138e109992e19d8d8e7729aa40d6d315c2cba4c8b823f963274b635d166b84b3fea3c82b18456e207dd3fb52c83df72a9fc6295", "username": "test", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
5	2026-08-03 09:55:52.924591+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 2, "sms": "6596935500", "role": null, "salt": "addc613ae4a69a4569d5ee73167d5928", "email": "ais-one", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGithub", "pnToken": "", "revoked": "", "githubId": 4284574, "password": "cb465c8f905e30f32591418aa138e109992e19d8d8e7729aa40d6d315c2cba4c8b823f963274b635d166b84b3fea3c82b18456e207dd3fb52c83df72a9fc6295", "username": "ais-one", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
6	2026-08-03 09:55:52.924591+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 3, "sms": "6596935500", "role": null, "salt": "addc613ae4a69a4569d5ee73167d5928", "email": "aaronjxz", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGmail,TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "cb465c8f905e30f32591418aa138e109992e19d8d8e7729aa40d6d315c2cba4c8b823f963274b635d166b84b3fea3c82b18456e207dd3fb52c83df72a9fc6295", "username": "aaronjxz", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
7	2026-08-03 10:01:15.84543+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 1, "sms": "6596935500", "role": null, "salt": "6701d41bd5ef054889aeeaee824ff31c", "email": "test", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "a6e4fcf2c908065ed1785c6b4185c0b94b61680eb596af210aaab1df3f6fde74f1226c331df23603e43def70a9bf6d94d129aec022fc4103ea8b275406a7495e", "username": "test", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
8	2026-08-03 10:01:15.84543+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 2, "sms": "6596935500", "role": null, "salt": "6701d41bd5ef054889aeeaee824ff31c", "email": "ais-one", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGithub", "pnToken": "", "revoked": "", "githubId": 4284574, "password": "a6e4fcf2c908065ed1785c6b4185c0b94b61680eb596af210aaab1df3f6fde74f1226c331df23603e43def70a9bf6d94d129aec022fc4103ea8b275406a7495e", "username": "ais-one", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
9	2026-08-03 10:01:15.84543+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 3, "sms": "6596935500", "role": null, "salt": "6701d41bd5ef054889aeeaee824ff31c", "email": "aaronjxz", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGmail,TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "a6e4fcf2c908065ed1785c6b4185c0b94b61680eb596af210aaab1df3f6fde74f1226c331df23603e43def70a9bf6d94d129aec022fc4103ea8b275406a7495e", "username": "aaronjxz", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
10	2026-08-03 10:13:06.994972+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 1, "sms": "6596935500", "role": null, "salt": "77972ddf29d533a9107e5680604ed5c3", "email": "test", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "aa89800cce24d0f218e39c4bc5ebc1e87061b494c216ef66dc88bda4447a9b5693efd32bf098a759c70ee6e2566b75fd004322d4e9ec1c83710f7955aeda3787", "username": "test", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
11	2026-08-03 10:13:06.994972+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 2, "sms": "6596935500", "role": null, "salt": "77972ddf29d533a9107e5680604ed5c3", "email": "ais-one", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGithub", "pnToken": "", "revoked": "", "githubId": 4284574, "password": "aa89800cce24d0f218e39c4bc5ebc1e87061b494c216ef66dc88bda4447a9b5693efd32bf098a759c70ee6e2566b75fd004322d4e9ec1c83710f7955aeda3787", "username": "ais-one", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
12	2026-08-03 10:13:06.994972+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 3, "sms": "6596935500", "role": null, "salt": "77972ddf29d533a9107e5680604ed5c3", "email": "aaronjxz", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGmail,TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "aa89800cce24d0f218e39c4bc5ebc1e87061b494c216ef66dc88bda4447a9b5693efd32bf098a759c70ee6e2566b75fd004322d4e9ec1c83710f7955aeda3787", "username": "aaronjxz", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
13	2026-08-03 10:26:38.665025+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 1, "sms": "6596935500", "role": null, "salt": "c86ee92c1eec07e3097e9361960faa1b", "email": "test", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "83aade060999a1f625178168d682200229234612646adcc36b2076c63be4f63ff92a3bfa33ac00dea36ac1882d0ab0c2c3ea42ebc1c92021672d55b780fbb013", "username": "test", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
14	2026-08-03 10:26:38.665025+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 2, "sms": "6596935500", "role": null, "salt": "c86ee92c1eec07e3097e9361960faa1b", "email": "ais-one", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGithub", "pnToken": "", "revoked": "", "githubId": 4284574, "password": "83aade060999a1f625178168d682200229234612646adcc36b2076c63be4f63ff92a3bfa33ac00dea36ac1882d0ab0c2c3ea42ebc1c92021672d55b780fbb013", "username": "ais-one", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
15	2026-08-03 10:26:38.665025+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 3, "sms": "6596935500", "role": null, "salt": "c86ee92c1eec07e3097e9361960faa1b", "email": "aaronjxz", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGmail,TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "83aade060999a1f625178168d682200229234612646adcc36b2076c63be4f63ff92a3bfa33ac00dea36ac1882d0ab0c2c3ea42ebc1c92021672d55b780fbb013", "username": "aaronjxz", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
16	2026-08-03 10:56:07.26296+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 1, "sms": "6596935500", "role": null, "salt": "4833b52888436ed2a42726e9c1109fe1", "email": "test", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "bffc33099b1c07d33a9c09b06ffa57da0f73be22094b645f798bb18cfdeb481b3101d3edb89633f48f61b7048eb90a301f8d7c5426a499ce7ac1cae1ae780cca", "username": "test", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
17	2026-08-03 10:56:07.26296+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 2, "sms": "6596935500", "role": null, "salt": "4833b52888436ed2a42726e9c1109fe1", "email": "ais-one", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGithub", "pnToken": "", "revoked": "", "githubId": 4284574, "password": "bffc33099b1c07d33a9c09b06ffa57da0f73be22094b645f798bb18cfdeb481b3101d3edb89633f48f61b7048eb90a301f8d7c5426a499ce7ac1cae1ae780cca", "username": "ais-one", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
18	2026-08-03 10:56:07.26296+00	users	INSERT	\N	\N	\N	\N	visiontech	172.23.0.3		\N	{"id": 3, "sms": "6596935500", "role": null, "salt": "4833b52888436ed2a42726e9c1109fe1", "email": "aaronjxz", "gaKey": "IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO", "roles": "TestGmail,TestGroup", "pnToken": "", "revoked": "", "githubId": null, "password": "bffc33099b1c07d33a9c09b06ffa57da0f73be22094b645f798bb18cfdeb481b3101d3edb89633f48f61b7048eb90a301f8d7c5426a499ce7ac1cae1ae780cca", "username": "aaronjxz", "smsOtpPin": null, "tenant_id": 1, "retryCount": null, "retryLimit": null, "retryReset": null, "telegramId": "183535134", "smsLastSent": null, "smsVerified": 0, "refreshToken": "", "telegramUsername": "aaronjxz"}	\N
\.


--
-- Data for Name: award; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.award (code, name) FROM stdin;
ac	Academic
sp	Sports
cv	Civics
\.


--
-- Data for Name: country; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.country (id, name, code, icc, updated) FROM stdin;
1206	Afghanistan	AF	+93	2026-08-03 10:56:07.287+00
1207	Albania	AL	+355	2026-08-03 10:56:07.287+00
1208	Algeria	DZ	+213	2026-08-03 10:56:07.287+00
1209	AmericanSamoa	AS	+1 684	2026-08-03 10:56:07.287+00
1210	Andorra	AD	+376	2026-08-03 10:56:07.287+00
1211	Angola	AO	+244	2026-08-03 10:56:07.287+00
1212	Anguilla	AI	+1 264	2026-08-03 10:56:07.287+00
1213	Antigua and Barbuda	AG	+1268	2026-08-03 10:56:07.287+00
1214	Argentina	AR	+54	2026-08-03 10:56:07.287+00
1215	Armenia	AM	+374	2026-08-03 10:56:07.287+00
1216	Aruba	AW	+297	2026-08-03 10:56:07.287+00
1217	Australia	AU	+61	2026-08-03 10:56:07.287+00
1218	Austria	AT	+43	2026-08-03 10:56:07.287+00
1219	Azerbaijan	AZ	+994	2026-08-03 10:56:07.287+00
1220	Bahamas	BS	+1 242	2026-08-03 10:56:07.287+00
1221	Bahrain	BH	+973	2026-08-03 10:56:07.287+00
1222	Bangladesh	BD	+880	2026-08-03 10:56:07.287+00
1223	Barbados	BB	+1 246	2026-08-03 10:56:07.287+00
1224	Belarus	BY	+375	2026-08-03 10:56:07.287+00
1225	Belgium	BE	+32	2026-08-03 10:56:07.287+00
1226	Belize	BZ	+501	2026-08-03 10:56:07.287+00
1227	Benin	BJ	+229	2026-08-03 10:56:07.287+00
1228	Bermuda	BM	+1 441	2026-08-03 10:56:07.287+00
1229	Bhutan	BT	+975	2026-08-03 10:56:07.287+00
1230	Bosnia and Herzegovina	BA	+387	2026-08-03 10:56:07.287+00
1231	Botswana	BW	+267	2026-08-03 10:56:07.287+00
1232	Brazil	BR	+55	2026-08-03 10:56:07.287+00
1233	British Indian Ocean Territory	IO	+246	2026-08-03 10:56:07.287+00
1234	Bulgaria	BG	+359	2026-08-03 10:56:07.287+00
1235	Burkina Faso	BF	+226	2026-08-03 10:56:07.287+00
1236	Burundi	BI	+257	2026-08-03 10:56:07.287+00
1237	Cambodia	KH	+855	2026-08-03 10:56:07.287+00
1238	Cameroon	CM	+237	2026-08-03 10:56:07.287+00
1239	Canada	CA	+1	2026-08-03 10:56:07.287+00
1240	Cape Verde	CV	+238	2026-08-03 10:56:07.287+00
1241	Cayman Islands	KY	+ 345	2026-08-03 10:56:07.287+00
1242	Central African Republic	CF	+236	2026-08-03 10:56:07.287+00
1243	Chad	TD	+235	2026-08-03 10:56:07.287+00
1244	Chile	CL	+56	2026-08-03 10:56:07.287+00
1245	China	CN	+86	2026-08-03 10:56:07.287+00
1246	Christmas Island	CX	+61	2026-08-03 10:56:07.287+00
1247	Colombia	CO	+57	2026-08-03 10:56:07.287+00
1248	Comoros	KM	+269	2026-08-03 10:56:07.287+00
1249	Congo	CG	+242	2026-08-03 10:56:07.287+00
1250	Cook Islands	CK	+682	2026-08-03 10:56:07.287+00
1251	Costa Rica	CR	+506	2026-08-03 10:56:07.287+00
1252	Croatia	HR	+385	2026-08-03 10:56:07.287+00
1253	Cuba	CU	+53	2026-08-03 10:56:07.287+00
1254	Cyprus	CY	+537	2026-08-03 10:56:07.287+00
1255	Czech Republic	CZ	+420	2026-08-03 10:56:07.287+00
1256	Denmark	DK	+45	2026-08-03 10:56:07.287+00
1257	Djibouti	DJ	+253	2026-08-03 10:56:07.287+00
1258	Dominica	DM	+1 767	2026-08-03 10:56:07.287+00
1259	Dominican Republic	DO	+1 849	2026-08-03 10:56:07.287+00
1260	Ecuador	EC	+593	2026-08-03 10:56:07.287+00
1261	Egypt	EG	+20	2026-08-03 10:56:07.287+00
1262	El Salvador	SV	+503	2026-08-03 10:56:07.287+00
1263	Equatorial Guinea	GQ	+240	2026-08-03 10:56:07.287+00
1264	Eritrea	ER	+291	2026-08-03 10:56:07.287+00
1265	Estonia	EE	+372	2026-08-03 10:56:07.287+00
1266	Ethiopia	ET	+251	2026-08-03 10:56:07.287+00
1267	Faroe Islands	FO	+298	2026-08-03 10:56:07.287+00
1268	Fiji	FJ	+679	2026-08-03 10:56:07.287+00
1269	Finland	FI	+358	2026-08-03 10:56:07.287+00
1270	France	FR	+33	2026-08-03 10:56:07.287+00
1271	French Guiana	GF	+594	2026-08-03 10:56:07.287+00
1272	French Polynesia	PF	+689	2026-08-03 10:56:07.287+00
1273	Gabon	GA	+241	2026-08-03 10:56:07.287+00
1274	Gambia	GM	+220	2026-08-03 10:56:07.287+00
1275	Georgia	GE	+995	2026-08-03 10:56:07.287+00
1276	Germany	DE	+49	2026-08-03 10:56:07.287+00
1277	Ghana	GH	+233	2026-08-03 10:56:07.287+00
1278	Gibraltar	GI	+350	2026-08-03 10:56:07.287+00
1279	Greece	GR	+30	2026-08-03 10:56:07.287+00
1280	Greenland	GL	+299	2026-08-03 10:56:07.287+00
1281	Grenada	GD	+1 473	2026-08-03 10:56:07.287+00
1282	Guadeloupe	GP	+590	2026-08-03 10:56:07.287+00
1283	Guam	GU	+1 671	2026-08-03 10:56:07.287+00
1284	Guatemala	GT	+502	2026-08-03 10:56:07.287+00
1285	Guinea	GN	+224	2026-08-03 10:56:07.287+00
1286	Guinea-Bissau	GW	+245	2026-08-03 10:56:07.287+00
1287	Guyana	GY	+595	2026-08-03 10:56:07.287+00
1288	Haiti	HT	+509	2026-08-03 10:56:07.287+00
1289	Honduras	HN	+504	2026-08-03 10:56:07.287+00
1290	Hungary	HU	+36	2026-08-03 10:56:07.287+00
1291	Iceland	IS	+354	2026-08-03 10:56:07.287+00
1292	India	IN	+91	2026-08-03 10:56:07.287+00
1293	Indonesia	ID	+62	2026-08-03 10:56:07.287+00
1294	Iraq	IQ	+964	2026-08-03 10:56:07.287+00
1295	Ireland	IE	+353	2026-08-03 10:56:07.287+00
1296	Israel	IL	+972	2026-08-03 10:56:07.287+00
1297	Italy	IT	+39	2026-08-03 10:56:07.287+00
1298	Jamaica	JM	+1 876	2026-08-03 10:56:07.287+00
1299	Japan	JP	+81	2026-08-03 10:56:07.287+00
1300	Jordan	JO	+962	2026-08-03 10:56:07.287+00
1301	Kazakhstan	KZ	+7 7	2026-08-03 10:56:07.287+00
1302	Kenya	KE	+254	2026-08-03 10:56:07.287+00
1303	Kiribati	KI	+686	2026-08-03 10:56:07.287+00
1304	Kuwait	KW	+965	2026-08-03 10:56:07.287+00
1305	Kyrgyzstan	KG	+996	2026-08-03 10:56:07.287+00
1306	Latvia	LV	+371	2026-08-03 10:56:07.287+00
1307	Lebanon	LB	+961	2026-08-03 10:56:07.287+00
1308	Lesotho	LS	+266	2026-08-03 10:56:07.287+00
1309	Liberia	LR	+231	2026-08-03 10:56:07.287+00
1310	Liechtenstein	LI	+423	2026-08-03 10:56:07.287+00
1311	Lithuania	LT	+370	2026-08-03 10:56:07.287+00
1312	Luxembourg	LU	+352	2026-08-03 10:56:07.287+00
1313	Madagascar	MG	+261	2026-08-03 10:56:07.287+00
1314	Malawi	MW	+265	2026-08-03 10:56:07.287+00
1315	Malaysia	MY	+60	2026-08-03 10:56:07.287+00
1316	Maldives	MV	+960	2026-08-03 10:56:07.287+00
1317	Mali	ML	+223	2026-08-03 10:56:07.287+00
1318	Malta	MT	+356	2026-08-03 10:56:07.287+00
1319	Marshall Islands	MH	+692	2026-08-03 10:56:07.287+00
1320	Martinique	MQ	+596	2026-08-03 10:56:07.287+00
1321	Mauritania	MR	+222	2026-08-03 10:56:07.287+00
1322	Mauritius	MU	+230	2026-08-03 10:56:07.287+00
1323	Mayotte	YT	+262	2026-08-03 10:56:07.287+00
1324	Mexico	MX	+52	2026-08-03 10:56:07.287+00
1325	Monaco	MC	+377	2026-08-03 10:56:07.287+00
1326	Mongolia	MN	+976	2026-08-03 10:56:07.287+00
1327	Montenegro	ME	+382	2026-08-03 10:56:07.287+00
1328	Montserrat	MS	+1664	2026-08-03 10:56:07.287+00
1329	Morocco	MA	+212	2026-08-03 10:56:07.287+00
1330	Myanmar	MM	+95	2026-08-03 10:56:07.287+00
1331	Namibia	NA	+264	2026-08-03 10:56:07.287+00
1332	Nauru	NR	+674	2026-08-03 10:56:07.287+00
1333	Nepal	NP	+977	2026-08-03 10:56:07.287+00
1334	Netherlands	NL	+31	2026-08-03 10:56:07.287+00
1335	Netherlands Antilles	AN	+599	2026-08-03 10:56:07.287+00
1336	New Caledonia	NC	+687	2026-08-03 10:56:07.287+00
1337	New Zealand	NZ	+64	2026-08-03 10:56:07.287+00
1338	Nicaragua	NI	+505	2026-08-03 10:56:07.287+00
1339	Niger	NE	+227	2026-08-03 10:56:07.287+00
1340	Nigeria	NG	+234	2026-08-03 10:56:07.287+00
1341	Niue	NU	+683	2026-08-03 10:56:07.287+00
1342	Norfolk Island	NF	+672	2026-08-03 10:56:07.287+00
1343	Northern Mariana Islands	MP	+1 670	2026-08-03 10:56:07.287+00
1344	Norway	NO	+47	2026-08-03 10:56:07.287+00
1345	Oman	OM	+968	2026-08-03 10:56:07.287+00
1346	Pakistan	PK	+92	2026-08-03 10:56:07.287+00
1347	Palau	PW	+680	2026-08-03 10:56:07.287+00
1348	Panama	PA	+507	2026-08-03 10:56:07.287+00
1349	Papua New Guinea	PG	+675	2026-08-03 10:56:07.287+00
1350	Paraguay	PY	+595	2026-08-03 10:56:07.287+00
1351	Peru	PE	+51	2026-08-03 10:56:07.287+00
1352	Philippines	PH	+63	2026-08-03 10:56:07.287+00
1353	Poland	PL	+48	2026-08-03 10:56:07.287+00
1354	Portugal	PT	+351	2026-08-03 10:56:07.287+00
1355	Puerto Rico	PR	+1 939	2026-08-03 10:56:07.287+00
1356	Qatar	QA	+974	2026-08-03 10:56:07.287+00
1357	Romania	RO	+40	2026-08-03 10:56:07.287+00
1358	Rwanda	RW	+250	2026-08-03 10:56:07.287+00
1359	Samoa	WS	+685	2026-08-03 10:56:07.287+00
1360	San Marino	SM	+378	2026-08-03 10:56:07.287+00
1361	Saudi Arabia	SA	+966	2026-08-03 10:56:07.287+00
1362	Senegal	SN	+221	2026-08-03 10:56:07.287+00
1363	Serbia	RS	+381	2026-08-03 10:56:07.287+00
1364	Seychelles	SC	+248	2026-08-03 10:56:07.287+00
1365	Sierra Leone	SL	+232	2026-08-03 10:56:07.287+00
1366	Singapore	SG	+65	2026-08-03 10:56:07.287+00
1367	Slovakia	SK	+421	2026-08-03 10:56:07.287+00
1368	Slovenia	SI	+386	2026-08-03 10:56:07.287+00
1369	Solomon Islands	SB	+677	2026-08-03 10:56:07.287+00
1370	South Africa	ZA	+27	2026-08-03 10:56:07.287+00
1371	South Georgia and the South Sandwich Islands	GS	+500	2026-08-03 10:56:07.287+00
1372	Spain	ES	+34	2026-08-03 10:56:07.287+00
1373	Sri Lanka	LK	+94	2026-08-03 10:56:07.287+00
1374	Sudan	SD	+249	2026-08-03 10:56:07.287+00
1375	Suriname	SR	+597	2026-08-03 10:56:07.287+00
1376	Swaziland	SZ	+268	2026-08-03 10:56:07.287+00
1377	Sweden	SE	+46	2026-08-03 10:56:07.287+00
1378	Switzerland	CH	+41	2026-08-03 10:56:07.287+00
1379	Tajikistan	TJ	+992	2026-08-03 10:56:07.287+00
1380	Thailand	TH	+66	2026-08-03 10:56:07.287+00
1381	Togo	TG	+228	2026-08-03 10:56:07.287+00
1382	Tokelau	TK	+690	2026-08-03 10:56:07.287+00
1383	Tonga	TO	+676	2026-08-03 10:56:07.287+00
1384	Trinidad and Tobago	TT	+1 868	2026-08-03 10:56:07.287+00
1385	Tunisia	TN	+216	2026-08-03 10:56:07.287+00
1386	Turkey	TR	+90	2026-08-03 10:56:07.287+00
1387	Turkmenistan	TM	+993	2026-08-03 10:56:07.287+00
1388	Turks and Caicos Islands	TC	+1 649	2026-08-03 10:56:07.287+00
1389	Tuvalu	TV	+688	2026-08-03 10:56:07.287+00
1390	Uganda	UG	+256	2026-08-03 10:56:07.287+00
1391	Ukraine	UA	+380	2026-08-03 10:56:07.287+00
1392	United Arab Emirates	AE	+971	2026-08-03 10:56:07.287+00
1393	United Kingdom	GB	+44	2026-08-03 10:56:07.287+00
1394	United States	US	+1	2026-08-03 10:56:07.287+00
1395	Uruguay	UY	+598	2026-08-03 10:56:07.287+00
1396	Uzbekistan	UZ	+998	2026-08-03 10:56:07.287+00
1397	Vanuatu	VU	+678	2026-08-03 10:56:07.287+00
1398	Wallis and Futuna	WF	+681	2026-08-03 10:56:07.287+00
1399	Yemen	YE	+967	2026-08-03 10:56:07.287+00
1400	Zambia	ZM	+260	2026-08-03 10:56:07.287+00
1401	Zimbabwe	ZW	+263	2026-08-03 10:56:07.287+00
1402	land Islands	AX		2026-08-03 10:56:07.287+00
1403	Antarctica	AQ	\N	2026-08-03 10:56:07.287+00
1404	Bolivia, Plurinational State of	BO	+591	2026-08-03 10:56:07.287+00
1405	Brunei Darussalam	BN	+673	2026-08-03 10:56:07.287+00
1406	Cocos (Keeling) Islands	CC	+61	2026-08-03 10:56:07.287+00
1407	Congo, The Democratic Republic of the	CD	+243	2026-08-03 10:56:07.287+00
1408	Cote d'Ivoire	CI	+225	2026-08-03 10:56:07.287+00
1409	Falkland Islands (Malvinas)	FK	+500	2026-08-03 10:56:07.287+00
1410	Guernsey	GG	+44	2026-08-03 10:56:07.287+00
1411	Holy See (Vatican City State)	VA	+379	2026-08-03 10:56:07.287+00
1412	Hong Kong	HK	+852	2026-08-03 10:56:07.287+00
1413	Iran, Islamic Republic of	IR	+98	2026-08-03 10:56:07.287+00
1414	Isle of Man	IM	+44	2026-08-03 10:56:07.287+00
1415	Jersey	JE	+44	2026-08-03 10:56:07.287+00
1416	Korea, Democratic People's Republic of	KP	+850	2026-08-03 10:56:07.287+00
1417	Korea, Republic of	KR	+82	2026-08-03 10:56:07.287+00
1418	Lao People's Democratic Republic	LA	+856	2026-08-03 10:56:07.287+00
1419	Libyan Arab Jamahiriya	LY	+218	2026-08-03 10:56:07.287+00
1420	Macao	MO	+853	2026-08-03 10:56:07.287+00
1421	Macedonia, The Former Yugoslav Republic of	MK	+389	2026-08-03 10:56:07.287+00
1422	Micronesia, Federated States of	FM	+691	2026-08-03 10:56:07.287+00
1423	Moldova, Republic of	MD	+373	2026-08-03 10:56:07.287+00
1424	Mozambique	MZ	+258	2026-08-03 10:56:07.287+00
1425	Palestinian Territory, Occupied	PS	+970	2026-08-03 10:56:07.287+00
1426	Pitcairn	PN	+872	2026-08-03 10:56:07.287+00
1427	Réunion	RE	+262	2026-08-03 10:56:07.287+00
1428	Russia	RU	+7	2026-08-03 10:56:07.287+00
1429	Saint Barthélemy	BL	+590	2026-08-03 10:56:07.287+00
1430	Saint Helena, Ascension and Tristan Da Cunha	SH	+290	2026-08-03 10:56:07.287+00
1431	Saint Kitts and Nevis	KN	+1 869	2026-08-03 10:56:07.287+00
1432	Saint Lucia	LC	+1 758	2026-08-03 10:56:07.287+00
1433	Saint Martin	MF	+590	2026-08-03 10:56:07.287+00
1434	Saint Pierre and Miquelon	PM	+508	2026-08-03 10:56:07.287+00
1435	Saint Vincent and the Grenadines	VC	+1 784	2026-08-03 10:56:07.287+00
1436	Sao Tome and Principe	ST	+239	2026-08-03 10:56:07.287+00
1437	Somalia	SO	+252	2026-08-03 10:56:07.287+00
1438	Svalbard and Jan Mayen	SJ	+47	2026-08-03 10:56:07.287+00
1439	Syrian Arab Republic	SY	+963	2026-08-03 10:56:07.287+00
1440	Taiwan, Province of China	TW	+886	2026-08-03 10:56:07.287+00
1441	Tanzania, United Republic of	TZ	+255	2026-08-03 10:56:07.287+00
1442	Timor-Leste	TL	+670	2026-08-03 10:56:07.287+00
1443	Venezuela, Bolivarian Republic of	VE	+58	2026-08-03 10:56:07.287+00
1444	Viet Nam	VN	+84	2026-08-03 10:56:07.287+00
1445	Virgin Islands, British	VG	+1 284	2026-08-03 10:56:07.287+00
1446	Virgin Islands, U.S.	VI	+1 340	2026-08-03 10:56:07.287+00
\.


--
-- Data for Name: fga_config; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.fga_config (id, store_id, auth_model_id, label, api_url, is_active, created_at, updated_at) FROM stdin;
\.


--
-- Data for Name: hard_delete_log; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.hard_delete_log (id, deleted_at, table_name, record_id, deleted_by, reason, deleted_data) FROM stdin;
\.


--
-- Data for Name: knex_migrations; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.knex_migrations (id, name, batch, migration_time) FROM stdin;
1	20230827094947_audit_logs.js	1	2026-08-03 09:33:01.058+00
2	20230827094948_initial.js	1	2026-08-03 09:33:01.131+00
3	20260415120000_audit_log.js	1	2026-08-03 09:33:01.15+00
4	20260415120001_hard_delete_log.js	1	2026-08-03 09:33:01.163+00
5	20260415120002_audit_trigger_func.js	1	2026-08-03 09:33:01.169+00
6	20260415120003_enforce_append_only_func.js	1	2026-08-03 09:33:01.172+00
7	20260415120004_audit_triggers.js	1	2026-08-03 09:33:01.174+00
8	20260416000000_fga_config.js	1	2026-08-03 09:33:01.181+00
9	20260416000001_rbac_tables.js	1	2026-08-03 09:33:01.216+00
\.


--
-- Data for Name: knex_migrations_lock; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.knex_migrations_lock (index, is_locked) FROM stdin;
1	0
\.


--
-- Data for Name: messages; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.messages (id, user_id, content, type, created_at, updated_at, reply_to_id) FROM stdin;
cb9df6ec-70a3-4480-a249-bde9de40001a	00000000-0000-0000-0000-000000000001	Welcome to VisionTech!	System	2026-08-03 11:11:39.119619+00	\N	\N
\.


--
-- Data for Name: permissions; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.permissions (id, name, description, created_at, updated_at) FROM stdin;
1	users:read	Read user records	2026-08-03 09:35:55.868891+00	2026-08-03 09:35:55.868891+00
2	users:write	Create and update users	2026-08-03 09:35:55.868891+00	2026-08-03 09:35:55.868891+00
3	reports:read	View reports	2026-08-03 09:35:55.868891+00	2026-08-03 09:35:55.868891+00
4	reports:export	Export report data	2026-08-03 09:35:55.868891+00	2026-08-03 09:35:55.868891+00
\.


--
-- Data for Name: role_permissions; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.role_permissions (role_id, permission_id) FROM stdin;
1	1
1	3
2	1
3	1
3	3
3	4
\.


--
-- Data for Name: roles; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.roles (id, tenant_id, name, description, created_at, updated_at) FROM stdin;
1	1	TestGroup	Standard group role	2026-08-03 09:35:55.871452+00	2026-08-03 09:35:55.871452+00
2	1	TestGithub	GitHub SSO users	2026-08-03 09:35:55.871452+00	2026-08-03 09:35:55.871452+00
3	1	TestGmail	Gmail SSO users	2026-08-03 09:35:55.871452+00	2026-08-03 09:35:55.871452+00
\.


--
-- Data for Name: state; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.state (id, country_name, code, name) FROM stdin;
41	United States	AL	Alabama
42	United States	AK	Alaska
43	United States	AR	Arkansas
44	United States	NE	Nebraska
45	United States	NY	New York
46	China	FJ	Fujian
47	China	GD	Guangdong
48	China	GZ	Guizhou
\.


--
-- Data for Name: student; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.student (id, "firstName", "lastName", avatar, kyc, awards, sex, age, gpa, "birthDate", "birthTime", country, state, "dateTimeTz", secret, remarks, updated_by, updated_at) FROM stdin;
151	first	last0				M	15	1.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
152	first	last1				F	16	2.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
153	first	last2				M	17	3.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
154	first	last3				F	18	4.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
155	first	last4				M	19	0.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
156	first	last5				F	20	1.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
157	first	last6				M	21	2.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
158	first	last7				F	22	3.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
159	first	last8				M	23	4.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
160	first	last9				F	24	0.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
161	first	last10				M	25	1.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
162	first	last11				F	26	2.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
163	first	last12				M	27	3.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
164	first	last13				F	28	4.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
165	first	last14				M	29	0.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
166	first	last15				F	30	1.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
167	first	last16				M	31	2.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
168	first	last17				F	32	3.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
169	first	last18				M	33	4.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
170	first	last19				F	34	0.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
171	first	last20				M	35	1.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
172	first	last21				F	36	2.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
173	first	last22				M	37	3.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
174	first	last23				F	38	4.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
175	first	last24				M	39	0.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
176	first	last25				F	40	1.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
177	first	last26				M	41	2.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
178	first	last27				F	42	3.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
179	first	last28				M	43	4.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
180	first	last29				F	44	0.00	1976-04-19	06:00:00	SG		2026-08-03 10:56:07.332+00	1234		someone	2026-08-03 10:56:07.332+00
\.


--
-- Data for Name: student_subject; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.student_subject ("studentId", "subjectCode", "gradeFinal", "gradeDate") FROM stdin;
\.


--
-- Data for Name: subject; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.subject (code, name, "passingGrade") FROM stdin;
EL1	English	40
EM	E Math	41
AM	A Math	42
PHY	Physics	43
CHEM	Chemistry	44
\.


--
-- Data for Name: t4t_audit_logs; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.t4t_audit_logs (id, "user", "timestamp", db_name, table_name, op, where_cols, where_vals, cols_changed, prev_values, new_values) FROM stdin;
\.


--
-- Data for Name: tenants; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.tenants (id, name, slug, plan, is_active, created_at, updated_at) FROM stdin;
1	Default	default	\N	t	2026-08-03 09:35:55.866165+00	2026-08-03 09:35:55.866165+00
\.


--
-- Data for Name: user_tenant_roles; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.user_tenant_roles (user_id, tenant_id, role_id) FROM stdin;
\.


--
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.users (id, roles, tenant_id, username, email, "githubId", password, salt, role, "retryLimit", "retryCount", "retryReset", "gaKey", "pnToken", revoked, "refreshToken", sms, "smsLastSent", "smsOtpPin", "smsVerified", "telegramId", "telegramUsername") FROM stdin;
1	TestGroup	1	test	test	\N	bffc33099b1c07d33a9c09b06ffa57da0f73be22094b645f798bb18cfdeb481b3101d3edb89633f48f61b7048eb90a301f8d7c5426a499ce7ac1cae1ae780cca	4833b52888436ed2a42726e9c1109fe1	\N	\N	\N	\N	IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO				6596935500	\N	\N	0	183535134	aaronjxz
2	TestGithub	1	ais-one	ais-one	4284574	bffc33099b1c07d33a9c09b06ffa57da0f73be22094b645f798bb18cfdeb481b3101d3edb89633f48f61b7048eb90a301f8d7c5426a499ce7ac1cae1ae780cca	4833b52888436ed2a42726e9c1109fe1	\N	\N	\N	\N	IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO				6596935500	\N	\N	0	183535134	aaronjxz
3	TestGmail,TestGroup	1	aaronjxz	aaronjxz	\N	bffc33099b1c07d33a9c09b06ffa57da0f73be22094b645f798bb18cfdeb481b3101d3edb89633f48f61b7048eb90a301f8d7c5426a499ce7ac1cae1ae780cca	4833b52888436ed2a42726e9c1109fe1	\N	\N	\N	\N	IZDXCUDYNQ4ESMZZNY4HGZSDJRAVGZCO				6596935500	\N	\N	0	183535134	aaronjxz
\.


--
-- Data for Name: websocket_connections; Type: TABLE DATA; Schema: public; Owner: visiontech
--

COPY public.websocket_connections (connection_id, user_id, connected_at, last_active_at, is_connected) FROM stdin;
\.


--
-- Name: audit_log_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.audit_log_id_seq', 18, true);


--
-- Name: country_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.country_id_seq', 1446, true);


--
-- Name: fga_config_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.fga_config_id_seq', 1, false);


--
-- Name: hard_delete_log_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.hard_delete_log_id_seq', 1, false);


--
-- Name: knex_migrations_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.knex_migrations_id_seq', 9, true);


--
-- Name: knex_migrations_lock_index_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.knex_migrations_lock_index_seq', 1, true);


--
-- Name: permissions_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.permissions_id_seq', 1, false);


--
-- Name: roles_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.roles_id_seq', 1, false);


--
-- Name: state_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.state_id_seq', 48, true);


--
-- Name: student_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.student_id_seq', 180, true);


--
-- Name: t4t_audit_logs_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.t4t_audit_logs_id_seq', 1, false);


--
-- Name: tenants_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.tenants_id_seq', 1, false);


--
-- Name: users_id_seq; Type: SEQUENCE SET; Schema: public; Owner: visiontech
--

SELECT pg_catalog.setval('public.users_id_seq', 1, false);


--
-- Name: __EFMigrationsHistory PK___EFMigrationsHistory; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public."__EFMigrationsHistory"
    ADD CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId");


--
-- Name: app_users app_users_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.app_users
    ADD CONSTRAINT app_users_pkey PRIMARY KEY (id);


--
-- Name: audit_log audit_log_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.audit_log
    ADD CONSTRAINT audit_log_pkey PRIMARY KEY (id);


--
-- Name: award award_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.award
    ADD CONSTRAINT award_pkey PRIMARY KEY (code);


--
-- Name: country country_code_unique; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.country
    ADD CONSTRAINT country_code_unique UNIQUE (code);


--
-- Name: country country_name_unique; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.country
    ADD CONSTRAINT country_name_unique UNIQUE (name);


--
-- Name: country country_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.country
    ADD CONSTRAINT country_pkey PRIMARY KEY (id);


--
-- Name: fga_config fga_config_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.fga_config
    ADD CONSTRAINT fga_config_pkey PRIMARY KEY (id);


--
-- Name: hard_delete_log hard_delete_log_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.hard_delete_log
    ADD CONSTRAINT hard_delete_log_pkey PRIMARY KEY (id);


--
-- Name: knex_migrations_lock knex_migrations_lock_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.knex_migrations_lock
    ADD CONSTRAINT knex_migrations_lock_pkey PRIMARY KEY (index);


--
-- Name: knex_migrations knex_migrations_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.knex_migrations
    ADD CONSTRAINT knex_migrations_pkey PRIMARY KEY (id);


--
-- Name: messages messages_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.messages
    ADD CONSTRAINT messages_pkey PRIMARY KEY (id);


--
-- Name: permissions permissions_name_unique; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.permissions
    ADD CONSTRAINT permissions_name_unique UNIQUE (name);


--
-- Name: permissions permissions_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.permissions
    ADD CONSTRAINT permissions_pkey PRIMARY KEY (id);


--
-- Name: role_permissions role_permissions_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.role_permissions
    ADD CONSTRAINT role_permissions_pkey PRIMARY KEY (role_id, permission_id);


--
-- Name: roles roles_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.roles
    ADD CONSTRAINT roles_pkey PRIMARY KEY (id);


--
-- Name: roles roles_tenant_id_name_unique; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.roles
    ADD CONSTRAINT roles_tenant_id_name_unique UNIQUE (tenant_id, name);


--
-- Name: state state_country_name_code_unique; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.state
    ADD CONSTRAINT state_country_name_code_unique UNIQUE (country_name, code);


--
-- Name: state state_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.state
    ADD CONSTRAINT state_pkey PRIMARY KEY (id);


--
-- Name: student student_firstname_lastname_unique; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.student
    ADD CONSTRAINT student_firstname_lastname_unique UNIQUE ("firstName", "lastName");


--
-- Name: student student_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.student
    ADD CONSTRAINT student_pkey PRIMARY KEY (id);


--
-- Name: student_subject student_subject_studentid_subjectcode_unique; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.student_subject
    ADD CONSTRAINT student_subject_studentid_subjectcode_unique UNIQUE ("studentId", "subjectCode");


--
-- Name: subject subject_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.subject
    ADD CONSTRAINT subject_pkey PRIMARY KEY (code);


--
-- Name: t4t_audit_logs t4t_audit_logs_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.t4t_audit_logs
    ADD CONSTRAINT t4t_audit_logs_pkey PRIMARY KEY (id);


--
-- Name: tenants tenants_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.tenants
    ADD CONSTRAINT tenants_pkey PRIMARY KEY (id);


--
-- Name: tenants tenants_slug_unique; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.tenants
    ADD CONSTRAINT tenants_slug_unique UNIQUE (slug);


--
-- Name: user_tenant_roles user_tenant_roles_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.user_tenant_roles
    ADD CONSTRAINT user_tenant_roles_pkey PRIMARY KEY (user_id, tenant_id, role_id);


--
-- Name: users users_email_unique; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_email_unique UNIQUE (email);


--
-- Name: users users_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_pkey PRIMARY KEY (id);


--
-- Name: websocket_connections websocket_connections_pkey; Type: CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.websocket_connections
    ADD CONSTRAINT websocket_connections_pkey PRIMARY KEY (connection_id);


--
-- Name: fga_config_is_active_index; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX fga_config_is_active_index ON public.fga_config USING btree (is_active);


--
-- Name: idx_audit_table; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX idx_audit_table ON public.audit_log USING btree (table_name, changed_at DESC);


--
-- Name: idx_audit_tenant; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX idx_audit_tenant ON public.audit_log USING btree (tenant_id, changed_at DESC);


--
-- Name: idx_audit_transaction; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX idx_audit_transaction ON public.audit_log USING btree (transaction_id);


--
-- Name: idx_audit_user; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX idx_audit_user ON public.audit_log USING btree (app_user_id, changed_at DESC);


--
-- Name: idx_hard_delete_deleted_by; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX idx_hard_delete_deleted_by ON public.hard_delete_log USING btree (deleted_by, deleted_at DESC);


--
-- Name: idx_hard_delete_record; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX idx_hard_delete_record ON public.hard_delete_log USING btree (record_id, deleted_at DESC);


--
-- Name: idx_hard_delete_table; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX idx_hard_delete_table ON public.hard_delete_log USING btree (table_name, deleted_at DESC);


--
-- Name: ix_app_users_email; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE UNIQUE INDEX ix_app_users_email ON public.app_users USING btree (email);


--
-- Name: ix_app_users_username; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE UNIQUE INDEX ix_app_users_username ON public.app_users USING btree (username);


--
-- Name: ix_messages_created_at; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX ix_messages_created_at ON public.messages USING btree (created_at);


--
-- Name: ix_messages_user_id; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX ix_messages_user_id ON public.messages USING btree (user_id);


--
-- Name: student_subject_studentid_index; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX student_subject_studentid_index ON public.student_subject USING btree ("studentId");


--
-- Name: t4t_audit_logs_timestamp_db_name_op_index; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX t4t_audit_logs_timestamp_db_name_op_index ON public.t4t_audit_logs USING btree ("timestamp", db_name, op);


--
-- Name: user_tenant_roles_user_id_tenant_id_index; Type: INDEX; Schema: public; Owner: visiontech
--

CREATE INDEX user_tenant_roles_user_id_tenant_id_index ON public.user_tenant_roles USING btree (user_id, tenant_id);


--
-- Name: users audit_users; Type: TRIGGER; Schema: public; Owner: visiontech
--

CREATE TRIGGER audit_users AFTER INSERT OR UPDATE ON public.users FOR EACH ROW EXECUTE FUNCTION public.audit_trigger_func();


--
-- Name: messages fk_messages_app_users_user_id; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.messages
    ADD CONSTRAINT fk_messages_app_users_user_id FOREIGN KEY (user_id) REFERENCES public.app_users(id) ON DELETE RESTRICT;


--
-- Name: messages fk_messages_messages_reply_to_id; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.messages
    ADD CONSTRAINT fk_messages_messages_reply_to_id FOREIGN KEY (reply_to_id) REFERENCES public.messages(id) ON DELETE RESTRICT;


--
-- Name: role_permissions role_permissions_permission_id_foreign; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.role_permissions
    ADD CONSTRAINT role_permissions_permission_id_foreign FOREIGN KEY (permission_id) REFERENCES public.permissions(id) ON DELETE CASCADE;


--
-- Name: role_permissions role_permissions_role_id_foreign; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.role_permissions
    ADD CONSTRAINT role_permissions_role_id_foreign FOREIGN KEY (role_id) REFERENCES public.roles(id) ON DELETE CASCADE;


--
-- Name: roles roles_tenant_id_foreign; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.roles
    ADD CONSTRAINT roles_tenant_id_foreign FOREIGN KEY (tenant_id) REFERENCES public.tenants(id) ON DELETE CASCADE;


--
-- Name: student_subject student_subject_studentid_foreign; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.student_subject
    ADD CONSTRAINT student_subject_studentid_foreign FOREIGN KEY ("studentId") REFERENCES public.student(id);


--
-- Name: student_subject student_subject_subjectcode_foreign; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.student_subject
    ADD CONSTRAINT student_subject_subjectcode_foreign FOREIGN KEY ("subjectCode") REFERENCES public.subject(code);


--
-- Name: user_tenant_roles user_tenant_roles_role_id_foreign; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.user_tenant_roles
    ADD CONSTRAINT user_tenant_roles_role_id_foreign FOREIGN KEY (role_id) REFERENCES public.roles(id) ON DELETE CASCADE;


--
-- Name: user_tenant_roles user_tenant_roles_tenant_id_foreign; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.user_tenant_roles
    ADD CONSTRAINT user_tenant_roles_tenant_id_foreign FOREIGN KEY (tenant_id) REFERENCES public.tenants(id) ON DELETE CASCADE;


--
-- Name: user_tenant_roles user_tenant_roles_user_id_foreign; Type: FK CONSTRAINT; Schema: public; Owner: visiontech
--

ALTER TABLE ONLY public.user_tenant_roles
    ADD CONSTRAINT user_tenant_roles_user_id_foreign FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- Name: TABLE audit_log; Type: ACL; Schema: public; Owner: visiontech
--

GRANT SELECT ON TABLE public.audit_log TO audit_reader;


--
-- Name: TABLE hard_delete_log; Type: ACL; Schema: public; Owner: visiontech
--

GRANT INSERT ON TABLE public.hard_delete_log TO admin_role;
GRANT SELECT ON TABLE public.hard_delete_log TO audit_reader;


--
-- PostgreSQL database dump complete
--

\unrestrict HU5TK5MH4tZfmBYAVMMjeqa4BTMNwzs05iQXz3SRcezkoWLeXHaduc4uN7512Sa

