import { Component, OnInit } from '@angular/core';
import { MatIconRegistry } from '@angular/material/icon';
import { DomSanitizer } from '@angular/platform-browser';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { ClientService } from 'src/app/_core/services';

@Component({
  selector: 'app-client-tabs',
  templateUrl: './client-tabs.component.html',
  styleUrls: ['./client-tabs.component.scss']
})
export class ClientTabsComponent implements OnInit {

  navLinks = [];
  currMember = {};
  isClientLoad = false;
  title;
  subTitle;


  currentLogInUser = JSON.parse(localStorage.getItem('currentUser'));
  private routeSub: Subscription;

  constructor(
    private route: ActivatedRoute,
    private clientService: ClientService,
    private router: Router,
    private matIconRegistry: MatIconRegistry,
    private domSanitizer: DomSanitizer

  ) {
    this.matIconRegistry.addSvgIcon(
      'event-note',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/event-note.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'attachment',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/attachment.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'work',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/work.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'star',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/star.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'people-outline',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/people-outline.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'bookmark',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/bookmark.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'cancel',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/cancel.svg')
    );
  }

  ngOnInit(): void {
    // Extract router param - curr client id
    this.routeSub = this.route.params.subscribe(params => {
      let memberId = +params['id'] //log the value of id
      if (memberId == 0) {
        this.currMember = null;
        this.clientService.initCurrMember(null);
        this.title = 'הוספת לקוח חדש';

        this.navLinks = [{
          label: 'לקוח חדש',
          link: `details`,
        }]

        this.isClientLoad = true;
      } else {
        this.clientService.getById(memberId)
          .subscribe(item => {
            this.currMember = item[0];
            this.clientService.initCurrMember(item[0]);
            this.title = 'ניהול לקוח';
            this.subTitle = item[0].name + ' | ' + item[0].tikMasHachnasaNum;

            this.navLinks = [
              {
                label: 'פרטי לקוח',
                link: `details`,
                index: 1,
                icon: "event-note"
              },
              {
                label: 'בנקים ואשראי',
                link: 'bank',
                index: 2,
                icon: "bookmark"
              },
              {
                label: 'אנשי קשר',
                link: 'contacts',
                index: 4,
                icon: "people-outline",
              },
              {
                label: 'עובדים',
                link: 'employee',
                index: 5,
                icon: 'work',
              },
              {
                label: 'קבצים',
                link: 'files',
                index: 5,
                icon: 'attachment',
              },
              {
                label: 'סיסמאות',
                link: 'password',
                index: 6,
                icon: "bookmark"
              },
              {
                label: 'אחראי לקוח',
                link: 'supervisor',
                index: 7,
                icon: 'star'
              },
              {
                label: 'הערות',
                link: 'comment',
                icon: 'star'
              },
            ];

            // this.navLinks = links.filter(link => {
            //   return this.currentLogInUser.userRoleId === 1 ? true : link.userRoleId !== 1;
            // });
            this.isClientLoad = true;
          })
      }
    });
  }

  goBack() {
    this.router.navigateByUrl(`pages/search-client`);
  }

  ngOnDestroy() {
    this.routeSub.unsubscribe();
    this.clientService.initCurrMember(null);
  }
}
