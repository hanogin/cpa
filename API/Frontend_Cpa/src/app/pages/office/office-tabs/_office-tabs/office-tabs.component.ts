import { Component } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { DialogFormModel } from 'src/app/_core/models';
import { ClientService, MasavService, ClientContactService, UtilService, AuthenticationService } from 'src/app/_core/services';
import { Location } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-office-tabs',
  templateUrl: './office-tabs.component.html',
  styleUrls: ['./office-tabs.component.scss']
})
export class OfficeTabsComponent {

  currentUser: any
  basePath = '';

  navLinks = [
    {
      label: 'אנשי קשר',
      link: this.basePath + 'info',
      index: 1
    },
    {
      label: 'סיסמאות',
      link: this.basePath + 'password',
      index: 1
    },
  ];

  constructor(
    private authenticationService: AuthenticationService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.currentUser = this.authenticationService.currentUserValue;
  }

  goBack(): void {
    this.router.navigate(['/pages/office']);
  }
}
