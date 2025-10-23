import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Book } from '../../models/book';
import { BookService } from '../../services/book.service';

@Component({
  selector: 'app-add-book',
  templateUrl: './add-book.component.html',
  styleUrls: ['./add-book.component.css']
})
export class AddBookComponent {
  book: Book = { id: 0, title: '', author: '', isbn: '', publicationYear: 0 };
  isLoading: boolean = false;
  currentYear: number = new Date().getFullYear();

  constructor(private bookService: BookService, private router: Router) { }

  onSubmit(): void {
    this.isLoading = true;
    this.bookService.addBook(this.book).subscribe({
      next: (result) => {
        this.isLoading = false;
        this.router.navigate(['/']);
      },
      error: (err) => {
        console.error('Error adding book:', err);
        this.isLoading = false;
        alert('Error adding book. Please check your input and try again.');
      }
    });
  }
}
