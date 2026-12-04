import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BookService, Book } from '../../services/book';
import { TableModule } from 'primeng/table';

@Component({
  selector: 'app-books',
  imports: [CommonModule, TableModule, FormsModule],
  templateUrl: './books.html',
  styleUrl: './books.css',
})
export class Books implements OnInit {
  books: Book[] = [];

  searchText: string = '';

  get filteredBooks() {
    return this.books.filter(book =>
      book.name.toLowerCase().includes(this.searchText.toLowerCase()) ||
      book.author.toLowerCase().includes(this.searchText.toLowerCase())
    );
  }

  newBook = {
    name: '',
    author: '',
    stock: 0
  };

 constructor(
  private bookService: BookService,
  private cdref: ChangeDetectorRef,
) {}

  ngOnInit(): void {
    this.bookService.getBooks().subscribe(data => {
      this.books = data;
      this.cdref.detectChanges();
    });
  }

  addBook(): void {
    this.bookService.addBook(this.newBook).subscribe(() => {
      this.newBook = {
        name: '',
        author: '',
        stock: 0
      };
      this.ngOnInit();
    });
  }

  borrowBook(bookId: number): void {
    this.bookService.borrowBook(bookId).subscribe(() => {
      this.ngOnInit();
    });
  }

  deleteBook(bookId: number): void {
    this.bookService.deleteBook(bookId).subscribe(() => {
      this.ngOnInit();
    });
  }
}