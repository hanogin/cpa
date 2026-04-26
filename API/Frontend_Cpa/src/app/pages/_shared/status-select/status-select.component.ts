import { Component, Input, Output, EventEmitter, ViewChild, Inject, SimpleChanges } from '@angular/core';
import { MatIconRegistry } from '@angular/material/icon';
import { MatSelect } from '@angular/material/select';
import { DomSanitizer } from '@angular/platform-browser';
import { CodeTablerRes } from 'src/app/_core/models';

@Component({
  selector: 'status-select',
  templateUrl: './status-select.component.html',
  styleUrls: ['./status-select.component.scss']
})
export class StatusSelectComponent {
  @Input() statusId!: number;
  @Input() statusList: any[] = [];
  @Input() showNone: boolean = false
  @Input() disabled: boolean = false
  @Input() disabledToolTip: string

  @Output() statusChange = new EventEmitter<number>();

  @ViewChild('selectRef') selectRef!: MatSelect;


  statusClassMap: { [key: string]: string[] } = {
    "naturel-color": ["אין עובדים"],
    "waiting-customer-color": ["ממתין לחומר", "ממתין לתיקונים", "נשלח דוח פיזור", "נשארו פתוחים", "דווח החזר"],
    "waiting-color": [
      "חומר הגיע", "נשלחו תלושים לאישור", "העברת משכורות",
      "נקלטו פקודות יומן", "דווח", "נשלח לאישור", "התקבל תקין", "התקבל היזון תקין",
      "נשארו פתוחים", "בהכנה", "הוקלד", "מחכה להכנסות"
    ],
    "success-color": ["תלושים אושרו", "הועבר תשלום", "סיום טיפול", "אושר", "שולם", "אושר ושולם", "בוצע", "החזר התקבל"],
    "error-color": ["נכשל בשידור", "התקבל היזון שגוי"]
  };


  statusColorMap: Map<string, string>;

  constructor(
    private matIconRegistry: MatIconRegistry,
    private domSanitizer: DomSanitizer) {
    this.matIconRegistry.addSvgIcon(
      'chevron-down',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/chevron-down.svg')
    );
  }

  // Emit status changes
  onStatusChange(value: number) {
    this.statusChange.emit(value);
  }

  // Open the select
  openSelect() {
    if (this.selectRef) {
      this.selectRef.open();
    }
  }

  ngOnInit() {
    this.statusColorMap = new Map(
      Object.entries(this.statusClassMap).flatMap(([colorClass, statuses]) =>
        statuses.map(status => [status, colorClass])
      )
    );
  }

  getStatusClass(selectedStatusId: number, codeTable: CodeTablerRes[]): string {
    const selectedCode = codeTable?.find((item) => item.value === selectedStatusId);
    const status = selectedCode ? selectedCode.label.trim() : '';
    return this.statusColorMap.get(status) || 'naturel-color';
  }

}
