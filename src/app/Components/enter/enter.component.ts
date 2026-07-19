import { Component, Input, OnInit } from '@angular/core';
import { User } from '../../Classes/User';
import { UsersService } from '../../Services/users.service';
import { FormGroup, FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { FormControl, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { Router, RouterModule } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { DialogComponent } from '../dialog/dialog.component';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-enter',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule, ReactiveFormsModule, MatCardModule, RouterModule],
  templateUrl: './enter.component.html',
  styleUrls: ['./enter.component.css']
})
export class EnterComponent implements OnInit {
  
  //סיסמא
  hide = true;
  //מייל
   email = new FormControl('', [Validators.required, Validators.email]);

  getErrorMessage() {
    if (this.email.hasError('required')) {
      return 'You must enter a value';
    }

    return this.email.hasError('email') ? 'Not a valid email' : '';
  }
  
  constructor(public sc: UsersService, public trips: Router, public dialog: MatDialog) {
    this.myThisUser = this.sc.getUsername();
  }
  ngOnInit(): void {
    var u = new User()
    u.id = 1037
    u.email = "batyam5014@gmail.com"
    u.firstHelp = "true"
    u.firstName = "בתיה"
    u.lastName = "ממן"
    u.phone = "0583205014"
    u.password = "Batya123"
this.saveUsername(u)
// בדיקות תקינות
    this.f = new FormGroup({
      
      'password': new FormControl(null, [Validators.required,  Validators.minLength(8), Validators.maxLength(10)]),
    })

// רשימת משתמשים
    this.sc.getAll().subscribe(
      succ => {

        this.ListU = succ;

      },
      err => { console.log(err) }
    )

  }
  f: FormGroup = new FormGroup({  })//משתנה של הטופס
  ListU: Array<User> = new Array<User>()//משתמשים
  thisUser: User = new User()// משתמש עכשוי
  myThisUser: User = new User()//משתמש עכשוי

  
// שליחת הנתונים
  send() {
    this.sc.getByEmailAndPassword(this.thisUser.email, this.thisUser.password).subscribe(
      succ => {
        if (this.thisUser.email == this.getUsername().email && this.thisUser.password == this.getUsername().password) {
          this.myThisUser.email = succ.email;
          this.myThisUser.firstHelp = succ.firstHelp;
          this.myThisUser.firstName = succ.firstName;
          this.myThisUser.id = succ.id;
          this.myThisUser.lastName = succ.lastName;
          this.myThisUser.password = succ.password;
          this.myThisUser.phone = succ.phone;

          //ניתוב של התחברות
          console.log("apear" + succ.email);

            this.trips.navigate([`./All Trips`])

        }
        else if (succ.id != 0) {
          this.myThisUser.email = succ.email;
          this.myThisUser.firstHelp = succ.firstHelp;
          this.myThisUser.firstName = succ.firstName;
          this.myThisUser.id = succ.id;
          this.myThisUser.lastName = succ.lastName;
          this.myThisUser.password = succ.password;
          this.myThisUser.phone = succ.phone;

          //ניתוב של התחברות
          console.log("apear" + succ.email);

            this.trips.navigate([`./All Trips`])

        }
        else {
          this.dialog.open(DialogComponent);

        }
      },
      err => { console.log(err) }
    )

  }
  
  get mail() {
    return this.f.controls['email']
  }
  get password() {
    return this.f.controls['password']
  }

  //local storage
  saveUsername(manager: User): void {
    this.sc.setItem('manager', manager);
  }

  getUsername() : User {
    const username = this.sc.getItem('manager');
  console.log(username);
  
    return username;
  }

}
