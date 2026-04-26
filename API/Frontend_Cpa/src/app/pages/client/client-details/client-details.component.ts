import { ViewportScroller } from '@angular/common';
import { Component, ElementRef, OnInit, Optional, ViewChild } from '@angular/core';
import { FormGroup, FormControl } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ActivatedRoute, NavigationExtras, Router } from '@angular/router';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { FormlyFieldConfig, FormlyFormOptions } from '@ngx-formly/core';
import { Observable } from 'rxjs';
import { ClientFileCreate, FormModel, FromType } from 'src/app/_core/models';
import { ClientService, GlobalService, UserService } from 'src/app/_core/services';
import { of } from 'rxjs';
import { FormlyType } from '../../_shared/formlyCustom/formly.enum';
import { MatDialogRef } from '@angular/material/dialog';
import { MatIconRegistry } from '@angular/material/icon';
import { DomSanitizer } from '@angular/platform-browser';

@Component({
  selector: 'app-client-details',
  templateUrl: './client-details.component.html',
  styleUrls: ['./client-details.component.scss']
})
export class ClientDetailsComponent implements OnInit {

  isLoading = false;
  currClient;
  form = new FormGroup({});
  model: any = {};
  options: FormlyFormOptions = {};
  fields: FormlyFieldConfig[];

  private clientId;
  constructor(
    private clientService: ClientService,
    private globalDataService: GlobalService,
    private userService: UserService,
    private routeNav: Router,
    private _snackBar: MatSnackBar,
    private mtxDialog: MtxDialog,
    private route: ActivatedRoute,
    private viewPortScroller: ViewportScroller,
    public snackBar: MatSnackBar,
    public matIconRegistry: MatIconRegistry,
    public domSanitizer: DomSanitizer,
    @Optional() public dialogRef: MatDialogRef<ClientDetailsComponent>

  ) {
    this.matIconRegistry.addSvgIcon(
      'cancel',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/cancel.svg')
    );
  }

  ngOnInit(): void {

    // Init form
    this.initForm();
  }
  originalUserCopy;
  initForm() {
    this.clientService.cuurentClient.subscribe(client => {
      this.currClient = client;
      if (client) {
        // Get current form by id
        this.clientService.getById(client.clientId)
          .subscribe(item => {
            let currCLient = item[0];
            // delete currCLient.clientId; // Remove property for 
            // delete currCLient.michpalUserName; // Remove property for 
            this.originalUserCopy = Object.assign({}, currCLient)
            this.model = currCLient;
            // this.form.setValue(currCLient);

            this.initFileds()
          })
      }
      this.initFileds();

      // this.form.disable();
    })

  }

  initFileds() {
    this.fields = [
      {
        fieldGroupClassName: 'row',
        fieldGroup: [
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'name',
            props: {
              label: 'שם',
              required: true,
            },
          },
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'tikMasHachnasaNum',
            props: {
              label: 'תיק מס הכנסה',
            },
            modelOptions: {
              updateOn: 'blur',
            },
            asyncValidators: {
              uniqueUsername: {
                expression: (control: FormControl) => {
                  if (this.originalUserCopy?.tikMasHachnasaNum == control.value) {
                    return of(true);
                  } else {
                    return this.clientService.getByTikMasHachnasaNum(control.value)
                  }
                },
                message: 'תיק מס הכנסה קיים במערכת',
              },
            },
          },
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'tikNikuim',
            props: {
              label: 'תיק ניכויים',
            }
          },
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'identityNumBenZug',
            props: {
              label: 'ת.ז בן זוג',
            },
            modelOptions: {
              updateOn: 'blur',
            },
            asyncValidators: {
              uniqueUsername: {
                expression: (control: FormControl) => {
                  if (this.originalUserCopy?.identityNumBenZug == control.value && this.originalUserCopy?.identityNumBenZug !== null) {
                    return of(true);
                  } else {
                    return this.clientService.getByIdentityNumBenZug(control.value)
                  }
                },
                message: 'תעודת הזהות קיימת במערכת',
              },
            },
          },
          {
            className: 'col-custom-5 custom-number',
            type: 'number',
            key: 'achuzMikdamot',
            props: {
              label: 'אחוז מקדמות',
            }
          },
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'address',
            props: {
              label: 'כתובת',
            }
          },
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'misparHishiMikdamot',
            props: {
              label: 'מספר אישי מקדמות',
            }
          },
          {
            className: 'col-custom-5',
            key: 'clientTypeId',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: 'סוג העוסק',
              required: true,
              data: this.globalDataService.getTTable('ClientType'),
            },
          },
          {
            className: 'col-custom-5',
            key: 'divuahMaamReportTypeId',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: 'מע"מ',
              required: true,
              data: this.globalDataService.getTTable('DivuachType'),
            },
          },
          {
            className: 'col-custom-5',
            key: 'scharTirchaTypeId',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: 'שכר טרחה',
              required: true,
              data: this.globalDataService.getTTable('scharTirchaType'),
            },
          },
        ],
      },
      {
        fieldGroupClassName: 'row',
        fieldGroup: [
          {
            className: 'col-custom-5 custom-number',
            type: 'number',
            key: 'scharTirchaBeforeMaam',
            props: {
              label: 'שכר טרחה ללא מעמ',
            }
          },
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'scharTirchaComment',
            props: {
              label: 'הערה לשכר טרחה',
            }
          },
          {
            className: 'col-custom-5 custom-date-picker-padding',
            type: 'datepicker',
            key: 'activityStartDate',
            props: {
              label: 'תאריך התחלת פעילות',
            }
          },
        ],
      },
      {
        className: 'section-label',
      },
      {
        fieldGroupClassName: 'row',
        fieldGroup: [
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'masavMosadSholeach',
            props: {
              label: 'מסב מוסד שולח',
            }
          },
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'masavNoseGemel',
            props: {
              label: 'מסב נושא גמל',
            }
          },
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'masavNoseSapakim',
            props: {
              label: 'מסב נושא ספקים',
            }
          },
          {
            className: 'col-custom-5 custom-input',
            type: 'input',
            key: 'masavNoseMascorot',
            props: {
              label: 'מסב נושא משכורות',
            }
          },
          {
            className: 'col-custom-5 custom-number',
            type: 'number',
            key: 'achuzNikuyBamakor',
            props: {
              label: 'אחוז ניכוי במקור',
            }
          },
        ],
      },
      {
        fieldGroupClassName: 'row',
        fieldGroup: [
          {
            className: 'col-custom-5 custom-date-picker-padding',
            type: 'datepicker',
            key: 'nikuyBamakorToDate',
            props: {
              label: 'ניכוי במקור עד',
            }
          },
          {
            className: 'col-custom-5',
            key: 'sugTipulTypeId',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: 'סוג טיפול',
              required: false,
              data: this.globalDataService.getTTable('SugTipulType'),
            },
          },
          {
            className: 'col-custom-5',
            key: 'divuahNikuimBituachLeumiTypeId',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: ' דיווח ניכויים ביטוח לאומי',
              required: false,
              data: this.globalDataService.getTTable('DivuachType'),
            },
          },
          {
            className: 'col-custom-5',
            key: 'divuahNikuimMasAchnasaTypeId',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: ' דיווח ניכויים מס הכנסה',
              required: false,
              data: this.globalDataService.getTTable('DivuachType'),
            },
          },
          {
            className: 'col-custom-5',
            key: 'divuahMikdamotTypeId',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: ' דיווח מיקדמות',
              required: false,
              data: this.globalDataService.getTTable('DivuachType'),
            },
          },
        ]
      },
      {
        template: '<div class="primary-divider section-divider"></div>',
      },
      {
        fieldGroupClassName: 'row',
        fieldGroup: [
          {
            className: 'col-lg-6 col-md-3 custom-input',
            type: 'input',
            key: 'paymentSalaryType',
            props: {
              label: 'אופן תשלום משכורות',
            }
          }
        ]
      },
      {
        fieldGroupClassName: 'flex-container',
        fieldGroup: [
          {
            className: 'item custom-checkbox',
            type: 'checkbox',
            key: 'isMikdamotInOther',
            props: {
              label: 'מקדמות משולמות אצל בן זוג או לקוח אחר',
              indeterminate: false
            },
          },
          {
            className: 'custom-checkbox',
            type: 'checkbox',
            key: 'isSalary',
            props: {
              label: 'משכורות',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isHomeExpense',
            props: {
              label: 'הוצאות ביתיות',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isBankReconciliations',
            props: {

              label: 'התאמות בנק',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isMatach',
            props: {

              label: 'מטח',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isReportAndPayMukdamot',
            props: {

              label: 'תשלום מקדמות לעובדים',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isSelfInvoice',
            props: {

              label: 'חשבונית שהמשרד מוציא',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isTashlumSapakimMasav',
            props: {

              label: 'תשלום ספקים במס"ב',
              indeterminate: false
            },
          },
          {
            className: 'ccol-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isTmichaHinuch',
            props: {

              label: 'תמיכה חינוך',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isMasaReport',
            props: {

              label: 'דוח מסב',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isSendTlushByMail',
            props: {

              label: 'תלושים במייל',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isMyMsavPaymnet',
            props: {

              label: 'תשלום שכר טרחה עצמאית במס"ב',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-checkbox',
            type: 'checkbox',
            key: 'isPcn',
            props: {
              label: 'pcn',
              indeterminate: false
            },
          },
          {
            className: 'col-custom-even custom-toggle',
            type: 'toggle',
            key: 'isActive',
            hide: !this.currClient,
            props: {
              label: 'האם לקוח פעיל?',
              indeterminate: false
            },
          },
        ],
      },
      {
        template: this.currClient ? '<div class="primary-divider section-divider"></div>' : '<div class="section-divider" style="margin-bottom: 60px;" ></div>',
      },
      {
        fieldGroupClassName: 'row',
        hide: !this.currClient,
        fieldGroup: [
          {
            className: 'col-3 custom-textarea',
            type: 'textarea-auto-resize',
            key: 'comment',
            props: {
              label: 'הוסיפ.י הערה חדשה...',
              autosize: true,
              rows: 8
            },
          },
        ]
      },
    ];
  }

  closeModal(): void {
    this.dialogRef.close();
  }

  onSubmit() {
    if (this.currClient) {

      // Edit
      let val: any = this.form.value;
      val.clientId = this.currClient.clientId;

      this.clientService.updateClient(val)
        .subscribe(item => {
          this.viewPortScroller.scrollToPosition([0, 0])
          this.routeNav.navigate([`pages/client/${this.currClient.clientId}/details`]);

          this.snackBar.open('פעולה בוצעה בהצלחה', 'OK', {
            duration: 2000,
            // here specify the position
            verticalPosition: 'top',
            panelClass: ['customSnack'],
          });
        })


    } else {
      // Add


      this.clientService.createClient(this.form.value)
        .subscribe(item => {
          this.viewPortScroller.scrollToPosition([0, 0])
          this.routeNav.navigate([`pages/client/${item}/details`]);
          this.dialogRef.close();
          this.snackBar.open('פעולה בוצעה בהצלחה', 'OK', {
            duration: 2000,
            // here specify the position
            verticalPosition: 'top',
            panelClass: ['customSnack'],
          });
        })
    }
  }
}
