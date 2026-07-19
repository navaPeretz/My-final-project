import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormGroup, FormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import {
  FormControl,
  FormGroupDirective,
  NgForm,
  Validators,
  ReactiveFormsModule,
} from '@angular/forms';
import { ErrorStateMatcher } from '@angular/material/core';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatCardModule } from '@angular/material/card';
import { User } from '../../Classes/User';
import { UsersService } from '../../Services/users.service';
import { Router, RouterModule } from '@angular/router';
import Swal from 'sweetalert2';
import { InventionsService } from '../../Services/inventions.service';
import { Inventions } from '../../Classes/Inventions';
import { Trip } from '../../Classes/Trip';



export class MyErrorStateMatcher implements ErrorStateMatcher {
  isErrorState(control: FormControl | null, form: FormGroupDirective | NgForm | null): boolean {
    const isSubmitted = form && form.submitted;
    return !!(control && control.invalid && (control.dirty || control.touched || isSubmitted));
  }
}

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    HttpClientModule,
    FormsModule, MatFormFieldModule, MatInputModule, MatIconModule, ReactiveFormsModule, MatButtonModule,
    MatSelectModule, MatCardModule, CommonModule, RouterModule],

  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  hide = true;
  email = new FormControl('', [Validators.required, Validators.email]);

  
  constructor(public sc: UsersService, public trips: Router, public inv: InventionsService) {
    this.newUser = this.sc.getUsername();
    this.todayDate = new Date();//התאריך הנוכחי

  }

  selected = new FormControl('true', [Validators.required, Validators.pattern('true')]);

  selectFormControl = new FormControl('true', [Validators.required, Validators.pattern('true')]);

  nativeSelectFormControl = new FormControl('true', [
    Validators.required,
    Validators.pattern('true'),
  ]);
  matcher = new MyErrorStateMatcher();
  newUser: User = new User()
  f: FormGroup = new FormGroup({})//משתנה של הטופס
  todayDate: Date = new Date()
  ngOnInit(): void {
    this.f = new FormGroup({
      'password': new FormControl(null, [Validators.required, Validators.minLength(8), Validators.maxLength(10)]),
    })
  }

  getErrorMessage() {
    if (this.email.hasError('required')) {
      return 'You must enter a value';
    }

    return this.email.hasError('email') ? 'Not a valid email' : '';
  }

  // הוספת משתמש
  send() {
    if (this.newUser.id != 0) {

      this.sc.update(this.newUser).subscribe(
        s => {
          debugger
          if (s == true) {
            Swal.fire(
              '!המשתמש עודכן בהצלחה👍',
              '',
              'success'
            );
          }
          else {
            Swal.fire(
              'לא ניתן לעדכן משתמש זה:(👎',
              '',
              'error'
            );
          }
        }
      )
    }
    else {
      this.sc.add(this.newUser).subscribe(
        succ => {

          this.sc.getAll().subscribe(
            su => {

              console.log(su)

            }

          )
          this.trips.navigate([`./All Trips`])

        },
        err => { console.log(err) }
      )
    }
  }


  Exit() {
    var l = new Array<Trip>()
    this.sc.getAllTrips(this.sc.getUsername().id).subscribe(
      succ => {
        succ.forEach(element => {
          debugger
          if (new Date(element.date) < this.todayDate) {
            l.push(element)
          }
        });
        
        if (succ.length == l.length) {
          l.forEach(e =>
            this.inv.del(e.id).subscribe(succ => { })

          )
          this.sc.del(this.sc.getUsername().id).subscribe(s => { })
        }
      }
    )
  }

  //תופס דינמי
  get password() {
    return this.f.controls['password']
  }

}
