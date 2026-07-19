import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Inventions } from '../Classes/Inventions';

@Injectable({
  providedIn: 'root'
})
export class InventionsService {

  constructor(public http: HttpClient) { }
  basisUrl: string = "https://localhost:7045/"

  del(id:number):Observable<boolean>{
    debugger
    return this.http.delete<boolean>(`${this.basisUrl}removeInvention?idInvention=${id}`)
  }

  add(i:Inventions)
  {
   
    return this.http.post<number>(`${this.basisUrl}NewInvention`, i)

  }
  

}

