import { Component, OnInit } from '@angular/core';
import { Book } from '../../models/book';
import { BookService } from '../../services/book.service';

@Component({
  selector: 'app-book-list',
  templateUrl: './book-list.component.html',
  styleUrls: ['./book-list.component.css']
})
export class BookListComponent implements OnInit {
  books: Book[] = [];
  searchTerm: string = '';
  isLoading: boolean = false;
  displayedColumns: string[] = ['id', 'title', 'author', 'isbn', 'publicationYear', 'actions'];

  constructor(private bookService: BookService) { }

  ngOnInit(): void {
    this.loadBooks();
  }

  loadBooks(): void {
    this.isLoading = true;
    this.bookService.searchBooks('').subscribe({
      next: (data) => {
        // Show first 20 books by default
        this.books = data.slice(0, 20);
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error loading books:', err);
        this.isLoading = false;
      }
    });
  }

  searchBooks(): void {
    this.isLoading = true;
    this.bookService.searchBooks(this.searchTerm).subscribe({
      next: (data) => {
        // If searching, show all matching results; otherwise show first 20
        this.books = this.searchTerm ? data : data.slice(0, 20);
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error searching books:', err);
        this.isLoading = false;
      }
    });
  }

  removeBook(id: number): void {
    if (confirm('Are you sure you want to remove this book?')) {
      this.isLoading = true;
      this.bookService.removeBook(id).subscribe({
        next: () => {
          this.searchBooks();
        },
        error: (err) => {
          console.error('Error removing book:', err);
          this.isLoading = false;
        }
      });
    }
  }
}
