import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { User } from '../Classes/User';
import { Inventions } from '../Classes/Inventions';
import { Trip } from '../Classes/Trip';


@Injectable({
  providedIn: 'root'
})
export class UsersService {
  private username: User = new User();

  constructor(public http : HttpClient) {}
  basisUrl: string = "https://localhost:7045/"

getAll() : Observable<Array<User>>{
  
  return this.http.get<Array<User>>(`${this.basisUrl}api/User`)
}

getAllTrips(id: number) : Observable<Array<Trip>>{
  
  return this.http.get<Array<Trip>>(`${this.basisUrl}AllTrip?id=${id}`)
}

getByEmailAndPassword(email: string, password: string) : Observable<User>{
  
  return this.http.get<User>(`${this.basisUrl}byMailAndPassword?email=${email}&password=${password}`)
}

add(u:User)
  {

    return this.http.post<number>(`${this.basisUrl}api/User`,u)

  }

  update(u: User):Observable<boolean>{

    return this.http.put<boolean>(`${this.basisUrl}api/User`, u)
  }

  del(id:number):Observable<boolean>{
    return this.http.delete<boolean>(`${this.basisUrl}api/User?id=${id}`)
  }

  setItem(key: string, value: any): void {
    localStorage.setItem(key, JSON.stringify(value));
  }

  // קריאת נתונים מ־localStorage
  getItem(key: string): any {
    const item = localStorage.getItem(key);
    return item ? JSON.parse(item) : null;
  }


  setUsername(username: User) {
    this.username = username;
  }

  getUsername(): User {
    return this.username;
  }

  
}

