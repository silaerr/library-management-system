import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Book {
  id: number;
  name: string;
  author: string;
  stock: number;
}

@Injectable({
  providedIn: 'root'
})
export class BookService {
  private apiUrl = 'https://localhost:7044/api/Books';

  constructor(private http: HttpClient) {}

  getBooks(): Observable<Book[]> {
    return this.http.get<Book[]>(this.apiUrl);
  }

 borrowBook(bookId: number) {
  return this.http.post(
    `${this.apiUrl.replace('/Books', '/Borrow')}/${bookId}`,
    null,
    { responseType: 'text' }
  );
}

deleteBook(bookId: number) {
    return this.http.delete(`${this.apiUrl}/${bookId}`);
  }

getMyBooks() {
  return this.http.get<any[]>(`${this.apiUrl.replace('/Books', '/Borrow/my-books')}`);
}

returnBook(bookId: number) {
  return this.http.post(
    `${this.apiUrl.replace('/Books', '/Borrow/Return')}/${bookId}`,
    null,
    { responseType: 'text' }
  );
}
addBook(book: any) {
  return this.http.post(this.apiUrl, book);
}
}
