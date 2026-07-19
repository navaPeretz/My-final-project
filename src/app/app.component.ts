import { Component, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HomeComponent } from './Components/home/home.component';
import { AllTripsComponent } from './Components/all-trips/all-trips.component';
import { LoginComponent } from './Components/login/login.component';
import { EnterComponent } from './Components/enter/enter.component';
import { HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { PersonalAreaComponent } from './Components/personal-area/personal-area.component';
import { User } from './Classes/User';
import { UsersService } from './Services/users.service';
import { MatInputModule } from '@angular/material/input';
import { MatCardModule } from '@angular/material/card';
import { ButtonModule } from 'primeng/button';
import { DetailsComponent } from './Components/details/details.component';


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet,  HomeComponent, AllTripsComponent, EnterComponent, LoginComponent, PersonalAreaComponent, RouterModule,
    CommonModule, RouterModule, HttpClientModule, MatInputModule,
    MatCardModule, ButtonModule, DetailsComponent

      ],
      
    
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})



export class AppComponent implements OnInit{

  constructor(public sc:UsersService){ }
  ngOnInit(): void {
     this.thisUser = this.sc.getUsername();
     
  }

  title = 'Trips';

  thisUser:User=new User()

}

