import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { UsersService } from '../../Services/users.service';
import { User } from '../../Classes/User';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-all-users',
  standalone: true,
  imports: [FormsModule, CommonModule, MatCardModule, MatButtonModule,
    MatFormFieldModule, MatSelectModule, ReactiveFormsModule, MatInputModule,
    HttpClientModule,//התחברות לשרת
    MatIconModule
  ],
  templateUrl: './all-users.component.html',
  styleUrl: './all-users.component.css'
})
export class AllUsersComponent implements OnInit{
  constructor(public us: UsersService) {
  }
  listU: Array<User> = new Array<User>()
  ngOnInit(): void {
    //רשימת כל המשתמשים
    this.us.getAll().subscribe(

      succ => {
        this.listU = succ; 
        
      },

      err => { console.log(err) }
    )


  }
}
