import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { UsersService } from '../../Services/users.service';
import { Router } from '@angular/router';
import { MatCard } from '@angular/material/card';

@Component({
  selector: 'app-dialog',
  standalone: true,
  imports: [MatCard],
  templateUrl: './dialog.component.html',
  styleUrl: './dialog.component.css'
})
export class DialogComponent {
  constructor(
    public dialogRef: MatDialogRef<DialogComponent>,
    public sc: UsersService, public trips: Router

  ) {}

  close(){
    this.dialogRef.close();

  }
  login(){
    this.trips.navigate([`./Login`])
   this.dialogRef.close();
  }
}
