import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TypeTrip } from '../Classes/TypeTrip';

@Injectable({
  providedIn: 'root'
})
export class TypeTripService {

  constructor(public http : HttpClient) { }
  basisUrl: string = "https://localhost:7045/"

  getAll() : Observable<Array<TypeTrip>>{
  
    return this.http.get<Array<TypeTrip>>(`${this.basisUrl}api/Trip/AllTypeTrip`)
  }
}
