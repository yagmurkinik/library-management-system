import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BookService } from '../../services/book';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-my-books',
  imports: [CommonModule],
  templateUrl: './my-books.html',
  styleUrl: './my-books.css',
})
export class MyBooks implements OnInit {
  myBooks: any[] = [];

  constructor(
  private bookService: BookService,
  private cd: ChangeDetectorRef
) {}

  ngOnInit(): void {
  this.bookService.getMyBooks().subscribe(data => {
    this.myBooks = data;
    this.cd.detectChanges();
  });
}
returnBook(bookId: number): void {
  this.bookService.returnBook(bookId).subscribe(() => {
    this.ngOnInit();
  });
}
}