import { Component } from '@angular/core';
import { LayoutService } from '../../../core/services/layout.service';

@Component({
  selector:'app-navbar',
  imports:[],
  templateUrl:'./navbar.html',
  styleUrl:'./navbar.css'
})
export class Navbar{

constructor(
public layoutService:LayoutService
){}

toggle(){

this.layoutService.toggleSidebar();

}

}