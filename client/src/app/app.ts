import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { NgFor } from '@angular/common';

@Component({
  // imports: [RouterOutlet],
  selector: 'app-root',
  styleUrls: ['./app.css'],
  templateUrl: './app.html'
})
export class App implements OnInit {
  protected readonly title = signal('client');
  protected users = signal<any>([]);

  private http = inject(HttpClient);
  
  ngOnInit(): void {
   this.getUsers();
  }
  
  getUsers() {
     this.http.get("https://localhost:5001").subscribe({
      next: response => this.users.set(response),
      error: error => console.log(error),
      complete() {
        console.log("Completed!");
      }
    })
  }
}
