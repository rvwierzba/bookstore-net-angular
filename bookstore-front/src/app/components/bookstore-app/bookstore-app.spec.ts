import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BookstoreApp } from './bookstore-app';

describe('BookstoreApp', () => {
  let component: BookstoreApp;
  let fixture: ComponentFixture<BookstoreApp>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BookstoreApp]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BookstoreApp);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
