import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AllTripsComponent } from './Components/all-trips/all-trips.component';
import { HomeComponent } from './Components/home/home.component';
import { EnterComponent } from './Components/enter/enter.component';
import { LoginComponent } from './Components/login/login.component';
import { PersonalAreaComponent } from './Components/personal-area/personal-area.component';
import { MyTripsComponent } from './Components/my-trips/my-trips.component';
import { AllUsersComponent } from './Components/all-users/all-users.component';

export const routes: Routes = [
  {path:'',component:HomeComponent}, 
  {path:'All Trips',component:AllTripsComponent},
  {path:'Enter',component:EnterComponent},
  {path:'Login',component:LoginComponent},
  {path:'Users',component:AllUsersComponent},
  {path:'Personal-Area',component:PersonalAreaComponent,

  children:[
    
    {path:'EditUser',component:LoginComponent},
    {path:'AllMyTrip',component:MyTripsComponent}

  ]}

];

