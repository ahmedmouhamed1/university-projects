CREATE TABLE Artist (
ID NUMBER (4) PRIMARY KEY,
Fname varchar2 (8) NOT NULL,
Lname varchar2 (8) NOT NULL,
Age number(2) NOT NULL,
Job varchar2 (20) NOT NULL,
Gender varchar2 (6) NOT NULL
)

CREATE TABLE Content (
ID NUMBER (4) PRIMARY KEY,
Release_Date DATE  NOT NULL,
Rating number (2,2) NOT NULL,
C_name varchar2 (20) NOT NULL,
C_type varchar2 (8)
)

CREATE TABLE Movies (
ID NUMBER(4) REFERENCES Content(ID) ,
No_of_parts number (2) NOT NULL
)

CREATE TABLE Tv_shows (
ID NUMBER (4) REFERENCES Content (ID) ,
No_of_seasons number (2) NOT NULL,
No_of_episodes number (3) NOT NULL
)

CREATE TABLE Works_on (
C_ID NUMBER (4) REFERENCES Content (ID) ,
A_ID NUMBER (4) REFERENCES Artist (ID) 
)

CREATE TABLE USERS (
Email varchar2 (30) PRIMARY KEY,
Username VARCHAR2 (12) NOT NULL,
Password VARCHAR2 (20) NOT NULL
)

CREATE TABLE WATCHES (
Email varchar2 (30) REFERENCES USERS (Email) ,
C_ID NUMBER (4) REFERENCES Content (ID) 
)

CREATE TABLE Genres(
Id number (2) PRIMARY KEY,
Genre_name VARCHAR2 (20) NOT NULL
)

CREATE TABLE Belonds_to (
C_ID NUMBER (4) REFERENCES Content (ID) ,
G_ID NUMBER (2) REFERENCES Genres (Id)
)










