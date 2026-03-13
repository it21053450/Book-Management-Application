import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { BookListComponent } from './components/book-list/book-list.component';
import { BookFormComponent } from './components/book-form/book-form.component';

/**
 * Application Routes
 * Defines all routes for the book management application
 */
const routes: Routes = [
  // Default route
  {
    path: '',
    component: BookListComponent,
    data: { title: 'Book Library' }
  },
  // Add book route
  {
    path: 'add-book',
    component: BookFormComponent,
    data: { title: 'Add New Book' }
  },
  // Edit book route
  {
    path: 'edit-book/:id',
    component: BookFormComponent,
    data: { title: 'Edit Book' }
  },
  // Wildcard route for 404
  {
    path: '**',
    redirectTo: ''
  }
];

/**
 * App Routing Module
 * Handles routing for the application
 */
@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
