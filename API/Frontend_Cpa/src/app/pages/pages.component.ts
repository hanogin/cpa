import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthenticationService, GlobalService } from '../_core/services';

@Component({
  selector: 'app-pages',
  templateUrl: './pages.component.html',
  styleUrls: ['./pages.component.scss']
})
export class PagesComponent implements OnInit {

  currentUser: any

  navLinks = [
    {
      label: 'לקוחות',
      link: '/pages/search-client',
      index: 1
    },
    {
      label: 'מידע משרד',
      link: '/pages/office-info',
      index: 2
    },
    {
      label: 'דיווח חודשי',
      link: '/pages/client-monthly-report',
      index: 3
    },
    {
      label: 'דיווח שנתי',
      link: '/pages/client-annual-report',
      index: 4
    },
    {
      label: 'משימות',
      link: '/pages/task',
      index: 5
    },
    {
      label: 'נוכחות',
      link: '/pages/attendance',
      index: 6
    },
    {
      label: 'פתקים',
      link: '/pages/notes',
      index: 6
    },
  ];

  constructor(
    private authenticationService: AuthenticationService,
    private router: Router,

  ) { }

  ngOnInit(): void {
    this.currentUser = this.authenticationService.currentUserValue;
  }

  logout() {
    this.authenticationService.logout();
    this.router.navigate(['/login']);
  }

  change(event) {

  }

}
