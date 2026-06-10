import { Component } from '@angular/core';
import { LayoutService } from '../../../core/services/layout.service';
import { RouterLink } from '@angular/router';

@Component({
selector:'app-sidebar',
imports:[RouterLink],
templateUrl:'./sidebar.html',
styleUrl:'./sidebar.css'
})
export class Sidebar{

constructor(
public layoutService:LayoutService
){}

}