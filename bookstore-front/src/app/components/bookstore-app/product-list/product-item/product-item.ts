import { Component } from '@angular/core';
import { Book } from '../model/Book';

@Component({
  selector: 'app-product-item',
  imports: [],
  templateUrl: './product-item.html',
  styleUrl: './product-item.css',
})
export class ProductItem {

  @Input()
  livro : Book;


}
