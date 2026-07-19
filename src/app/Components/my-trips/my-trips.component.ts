import { Component, OnInit } from '@angular/core';
import { HttpClientModule } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDialog } from '@angular/material/dialog';
import { TripsService } from '../../Services/trips.service';
import { TypeTripService } from '../../Services/type-trip.service';
import { UsersService } from '../../Services/users.service';
import { Trip } from '../../Classes/Trip';
import { TypeTrip } from '../../Classes/TypeTrip';
import { DetailsComponent } from '../details/details.component';
import { InventionsService } from '../../Services/inventions.service';
import Swal from 'sweetalert2';
import { Inventions } from '../../Classes/Inventions';

@Component({
  selector: 'app-my-trips',
  standalone: true,
  imports: [FormsModule, CommonModule, MatCardModule, MatButtonModule,
    MatFormFieldModule, MatSelectModule, ReactiveFormsModule, MatInputModule,
    HttpClientModule,//התחברות לשרת
  ],
  templateUrl: './my-trips.component.html',
  styleUrl: './my-trips.component.css'
})
export class MyTripsComponent implements OnInit {
  selectedItem: string;//איזה סוג
  selectedItem2: string;//איזה סוג

  todayDate: Date = new Date();//התאריך הנוכחי
  listT: Array<Trip> = new Array<Trip>()
  ListTT: Array<TypeTrip> = new Array<TypeTrip>()
  //הבנאי מקבל תיבת דיטלוג ו 2 סרויסים
  constructor(public sc: UsersService, public sTT: TypeTripService, public dialog: MatDialog, public inv: InventionsService, public trips: TripsService) {
    this.selectedItem = 'Type Trip';
    this.selectedItem2 = 'All';


  }

  ngOnInit(): void {
    //רשימת כל הטיולים
    this.sc.getAllTrips(this.sc.getUsername().id).subscribe(

      succ => {
        this.listT = succ;
        this.sTT.getAll().subscribe(//רשימת כל הסוגים
          succ => {
            this.ListTT = succ;
          },
          err => { console.log(err) }
        )
      },

      err => { console.log(err) }
    )
  }

   //פונקציית השוואה בין תאריכים
   compareDates(d: Date): boolean {

    return this.todayDate > new Date(d);

  }
  //סינון
  filter1() {

    this.sc.getAllTrips(this.sc.getUsername().id).subscribe(

      succ => {

        this.listT = succ.filter(t => (t.nameType == this.selectedItem || this.selectedItem == "nameType"));
      })

  }

  filter2() {

    this.sc.getAllTrips(this.sc.getUsername().id).subscribe(

      succ => {
        debugger
        if (this.selectedItem2 == "After")
          this.listT = succ.filter(t => (new Date(t.date) > new Date()));
        else {
          this.listT = succ.filter(t => (new Date(t.date) < new Date() || this.selectedItem2 == "All"));
        }
      })

  }
  //ביטול הזמנה
  cancel(id: number){
    let inve = 0
    this.trips.getAllInv(id).subscribe(succ => {debugger 
      let idU = this.sc.getUsername().id
      succ.find(e => {debugger
         e.idUser == idU; inve = e.id});
      this.inv.del(inve).subscribe(succ => (Swal.fire('ההזמנה בוטלה בהצלחה', '', 'info')))
    this.sc.getAllTrips(idU).subscribe(

      succ => {
        this.listT = succ;
        
      },

      err => { console.log(err) }
    )
    })
    
  }
  //פתיחת פרטי המוצר
  send(id: number) {
    this.dialog.open(DetailsComponent, { data: { id } });
  }
}







