import { Component, OnInit } from '@angular/core';
import { Trip } from '../../Classes/Trip';
import { TripsService } from '../../Services/trips.service';
import { HttpClientModule } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { TypeTripService } from '../../Services/type-trip.service';
import { TypeTrip } from '../../Classes/TypeTrip';
import { MatDialog } from '@angular/material/dialog';
import { DetailsComponent } from '../details/details.component';


@Component({
  selector: 'app-all-trips',
  standalone: true,
  imports: [
    FormsModule, CommonModule, MatCardModule, MatButtonModule,
    MatFormFieldModule, MatSelectModule, ReactiveFormsModule, MatInputModule,
    HttpClientModule,//התחברות לשרת
  ],
  templateUrl: './all-trips.component.html',
  styleUrls: ['./all-trips.component.css']
})
export class AllTripsComponent implements OnInit {
  selectedItem: string;//איזה סוג
  todayDate: Date = new Date();//התאריך הנוכחי

  //הבנאי מקבל תיבת דיטלוג ו 2 סרויסים
  constructor(public sc: TripsService, public stt: TypeTripService, public dialog: MatDialog) {
    this.selectedItem = 'Type Trip';

  }

  ngOnInit(): void {
    //רשימת כל הטיולים
    this.sc.getAll().subscribe(

      succ => {
        this.ListC = succ; console.log(this.ListC)
        this.stt.getAll().subscribe(//רשימת כל הסוגים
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

    this.sc.getAll().subscribe(
      // הפרמטר הראשון לעולם יהיה הצלחה
      //והוא מכיל את הערך שהוחזר
      succ => {
        // if(this.selectedItem != 'nameType'){
        this.ListC = succ.filter(t => (t.nameType == this.selectedItem || this.selectedItem == "nameType"));
        // }      
      })

  }
  //פתיחת פרטי המוצר
  send(id: number) {
    this.dialog.open(DetailsComponent, { data: { id } });
  }
  ListC: Array<Trip> = new Array<Trip>()//כל הטיולים
  ListTT: Array<TypeTrip> = new Array<TypeTrip>()//כל סוגי הטיולים



}
