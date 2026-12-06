# University Projects — Ain Shams University (FCIS), 2020–2025

Coursework projects from my B.Sc. in Computer and Information Sciences (Computer Systems).
Each folder is self-contained.

| Project | Language / tools | What it does |
|---|---|---|
| [csharp-image-encryption-compression](csharp-image-encryption-compression) | C#, WinForms | Encrypts images with an LFSR stream cipher (seed + tap index) and compresses each colour channel with Huffman coding; decrypts and decompresses back. Algorithms course. |
| [csharp-classical-ciphers](csharp-classical-ciphers) | C#, .NET Framework | Security course library: Caesar, monoalphabetic and Playfair ciphers (encrypt, decrypt and key analysis) with a Playfair test suite. |
| [java-chat-app](java-chat-app) | Java, Swing, MySQL (JDBC) | Desktop chat app with login, contacts, group chats, stories and user profiles. |
| [oracle-shahed-streaming-db](oracle-shahed-streaming-db) | Oracle 11g SQL, Oracle Forms | "Shahed" streaming-platform database: content, movies, TV shows, artists, genres, users and watch history, with Oracle Forms screens. |
| [cpp-course-management-system](cpp-course-management-system) | C++ | Console course management system for students, courses and marks, stored in text files. Structured programming course. |
| [web-coffee-shop](web-coffee-shop) | HTML, CSS | Login and registration pages for a coffee shop site. |

## Credits

- The image encryption project started from the course's ImageEncryptCompress template (FCIS); the
  encryption, Huffman compression and UI logic were added for the project.
- The security library started from the course's SecurityPackage template; the implemented algorithms are
  listed in that folder's README.

## Running

- C# projects: open the `.sln` in Visual Studio (Windows, .NET Framework 4.x).
- Java chat app: create a MySQL database named `chatapp`, set `CHATAPP_DB_URL`, `CHATAPP_DB_USER` and
  `CHATAPP_DB_PASSWORD`, add the MySQL Connector/J jar to the classpath and run `application.Main`.
- C++: compile `Source.cpp` with any C++ compiler; it reads and writes the files in `Courses_file/` and `Students_file/`.
- Oracle: run `SHAHED.sql` in Oracle 11g; open the `.fmb` forms in Oracle Forms Builder.
