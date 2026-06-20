import { Component, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from "@angular/router";
import { SpinnerComponent } from "../../../shared/spinner/spinner.component";
import { NgClass } from "../../../../../node_modules/@angular/common";


@Component({
  selector: 'app-main-layout',
  templateUrl: './main-layout.component.html',
  styleUrls: ['./main-layout.component.css'],
  imports: [RouterLink, RouterOutlet, SpinnerComponent, NgClass, RouterLinkActive] 
})
export class MainLayoutComponent implements OnInit {

  sidebarOpen: boolean = false;

  toggleSidebar() {
    this.sidebarOpen = !this.sidebarOpen;
  }

  get sidebarClass() {
    return this.sidebarOpen 
      ? 'col-8 col-md-4'
      : 'collapse col-lg-2';
  }

  constructor() { }

  ngOnInit() {
  }

}
