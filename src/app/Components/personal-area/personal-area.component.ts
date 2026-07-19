import { Component } from '@angular/core';
import { UsersService } from '../../Services/users.service';
import { MatButtonModule } from '@angular/material/button';
import { RouterModule, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-personal-area',
  standalone: true,
  imports: [RouterOutlet, RouterModule,
    CommonModule, RouterModule, 

      ],
  templateUrl: './personal-area.component.html',
  styleUrl: './personal-area.component.css'
})
export class PersonalAreaComponent {

}
