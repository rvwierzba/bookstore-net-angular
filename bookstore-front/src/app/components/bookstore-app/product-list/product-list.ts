import { Component } from '@angular/core';
import { BooksService } from './product-list.component.service';

@Component({
  selector: 'app-product-list',
  imports: [],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css',
})
export class ProductList {

  livros : any
  bookService : BooksService

  constructor(bookService: BooksService)
  {
    this.bookService = bookService;
  }

  ngOnInit(): void{
    this.livros = this.bookService.getBook().subscribe(
      (data) => {
        this.livros = data;
        //console.log(this.livros);
      }
    );
  }

}
