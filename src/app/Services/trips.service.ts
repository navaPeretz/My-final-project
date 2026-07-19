import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Trip } from '../Classes/Trip';
import { Inventions } from '../Classes/Inventions';

@Injectable({
  providedIn: 'root'
})
export class TripsService {
  //הזרקת המשתנה כדי להשתמש בשרת
  constructor(public http: HttpClient) { }
  basisUrl: string = "https://localhost:7045/"
  // כל הטיולים
  getAll(): Observable<Array<Trip>> {

    return this.http.get<Array<Trip>>(`${this.basisUrl}api/Trip`)
  }

  //ID טיול לפי ה 
  getById(id: number): Observable<Trip> {

    return this.http.get<Trip>(`${this.basisUrl}byId?id=${id}`)
  }

  getAllInv(id: number):Observable<Array<Inventions>> {

    return this.http.get<Array<Inventions>>(`${this.basisUrl}InventionToTrip?id=${id}`)
  }

}


