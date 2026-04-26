import { Component, OnInit, ChangeDetectorRef, OnDestroy, AfterViewInit } from '@angular/core';
import { MediaMatcher } from '@angular/cdk/layout';
import { timer } from 'rxjs';
import { Subscription } from 'rxjs';
import { AuthenticationService, GlobalService, SpinnerService } from 'src/app/_core/services';
import { AuthGuard } from 'src/app/_core/helpers';
import { MatIconRegistry } from '@angular/material/icon';
import { DomSanitizer } from '@angular/platform-browser';


@Component({
  selector: 'app-layout',
  templateUrl: './layout.component.html',
  styleUrls: ['./layout.component.scss']
})
export class LayoutComponent implements OnInit, OnDestroy, AfterViewInit {

  private _mobileQueryListener: () => void;
  mobileQuery: MediaQueryList;
  showSpinner: boolean = false;
  userName: string = "";
  isAdmin: boolean = false;
  isOfficeExpanded = false;
  isReportExpanded = false;
  isDesktopExpanded = false;

  currentLogInUser = JSON.parse(localStorage.getItem('currentUser'));
  private autoLogoutSubscription: Subscription = new Subscription;

  constructor(private changeDetectorRef: ChangeDetectorRef,
    private media: MediaMatcher,
    public spinnerService: SpinnerService,
    private authService: AuthenticationService,
    private authGuard: AuthGuard,
    private matIconRegistry: MatIconRegistry,
    private globalService: GlobalService,

    private domSanitizer: DomSanitizer) {

    this.mobileQuery = this.media.matchMedia('(max-width: 1000px)');
    this._mobileQueryListener = () => changeDetectorRef.detectChanges();
    // tslint:disable-next-line: deprecatiobuildingsn
    this.mobileQuery.addListener(this._mobileQueryListener);
    this.matIconRegistry.addSvgIcon(
      'funda',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/funda.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'office',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/office.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'calendar-check',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/calendar-check.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'calendar3',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/calendar3.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'list-task',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/list-task.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'people',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/people.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'id-card',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/id-card.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'stars',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/stars.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'sticky-note',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/sticky-note.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'light-blue-smile',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/light-blue-smile.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'user',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/user.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'chevron-left',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/chevron-left.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'attachment',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/attachment.svg')
    );

  }

  ngOnInit(): void {
    const user = this.authService.currentUserValue;

    // this.isAdmin = user.isAdmin;
    // this.userName = user.fullName;

    // Auto log-out subscription
    // const timer$ = timer(2000, 5000);
    // this.autoLogoutSubscription = timer$.subscribe(() => {
    //     this.authGuard.canActivate();
    // });

    this.globalService.getAllTTable()

  }

  ngOnDestroy(): void {
    // tslint:disable-next-line: deprecation
    this.mobileQuery.removeListener(this._mobileQueryListener);
    this.autoLogoutSubscription.unsubscribe();
  }

  ngAfterViewInit(): void {
    this.changeDetectorRef.detectChanges();
  }

  logout() {
    this.authService.logout()
    window.location.reload();
  }

}