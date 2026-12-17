# Summer School Course Registration

A web app where students register for summer school courses based on available places, and teachers manage courses, grades and announcements. I prepared it for a project course at university.

I took an existing student information system as the base and adapted it into a summer school registration system. This repository contains the code of the pages I added and screenshots of the app. The interface is in Turkish.

## Pages I added

| Page | Purpose |
|---|---|
| `OgrenciDersKaydı.aspx` | Course registration: lists the courses with their remaining places and registers the student for the selected one. Each registration reduces the number of places by one. Full courses cannot be selected, and the same course cannot be selected twice. |
| `OgrenciDersler.aspx` | My courses: shows the courses the student is registered for. |
| `OgrenciBul.aspx` | Student search: lets teachers find a student by name or number. |

The code is in the `sayfalar/` folder.

## Screenshots

### Course registration

![Course registration](docs/ders-kaydi.png)

### Registered courses

![Registered courses](docs/kayitli-dersler.png)

### Student search

![Student search](docs/ogrenci-bul.png)

### Teacher panel: course list

![Course list](docs/ders-listesi.png)

### Login

![Login](docs/giris.png)

## Technologies

C#, ASP.NET Web Forms, SQL Server, ADO.NET, Bootstrap, HTML, CSS
