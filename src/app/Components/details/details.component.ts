import { Component, Inject, OnInit } from '@angular/core';
import { TripsService } from '../../Services/trips.service';
import { Trip } from '../../Classes/Trip';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { HttpClientModule } from '@angular/common/http';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { InventionsService } from '../../Services/inventions.service';
import { Inventions } from '../../Classes/Inventions';
import { UsersService } from '../../Services/users.service';
import Swal from 'sweetalert2';
import { User } from '../../Classes/User';

@Component({
  selector: 'app-details',
  standalone: true,
  imports: [FormsModule, CommonModule, MatCardModule, MatButtonModule,
    MatFormFieldModule, MatSelectModule, ReactiveFormsModule, MatInputModule,
    HttpClientModule,//התחברות לשרת
  ],
  templateUrl: './details.component.html',
  styleUrl: './details.component.css'
})
export class DetailsComponent implements OnInit {

  constructor(public sc: TripsService, public us: UsersService, public is: InventionsService, public dialogRef: MatDialogRef<DetailsComponent>, @Inject(MAT_DIALOG_DATA) public data: any) { }


  ngOnInit(): void {

    this.sc.getById(this.data.id).subscribe(
      succ => {
        this.thisTrip = succ
      }
    )

  }
  // פתיחת דיב לפרטי הזמנה
  invent() {
    this.inv = true

  }

  isTripOrdered: boolean = false;


  //ביצוע הזמנה
  send() {
    this.invention.idTrip = this.thisTrip.id
    this.invention.idUser = this.us.getUsername().id
    this.isTripOrdered = true;

    // הוספה למסד
    this.is.add(this.invention).subscribe(
      succ => {
        console.log(succ);
        if (succ != -1 && succ != 0) {
          this.inv = false
          var n = this.thisTrip.numEmptyPlace - this.invention.numPlace
          this.thisTrip.numEmptyPlace = n
          Swal.fire(
            'הטיול הוזמן בהצלחה!👍',
            '',
            'success'
          );
        }
        else {
          Swal.fire(
            '👎אין מקומות פנויים',
            '',
            'error'
          );
        }
      }, err => {
        Swal.fire(
          '👎אחד או יותר מהנתונים שהזנת שגוי',
          '',
          'error'
        );
      })

  }
  //פונקציה לסגירת הדיב
  cls() {
    this.inv = false

  }
  thisTrip: Trip = new Trip()//הטיול הנוכחי
  inv: boolean = false//הצג/הסתר דיב
  invention: Inventions = new Inventions//פרטי הזמנה
  thisUser: User = this.us.getUsername()//המשתמש הנוכחי
}
