import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { MatIconRegistry } from '@angular/material/icon';
import { CommentType } from 'src/app/_core/enum';
import { ClientService, CommentOverlayService, GlobalService, UtilService } from 'src/app/_core/services';
import { slideInOutAnimation } from './slide-in.animation';

@Component({
  selector: 'app-commnet-overlay',
  templateUrl: './commnet-overlay.component.html',
  styleUrls: ['./commnet-overlay.component.scss'],
  animations: [slideInOutAnimation], // Include the animation
})
export class CommnetOverlayComponent implements OnInit {

  @Output() close: EventEmitter<void> = new EventEmitter<void>();

  public commentType = CommentType;

  constructor(
    public commentOverlayService: CommentOverlayService,
    public globalService: GlobalService,
    private matIconRegistry: MatIconRegistry,
    private clientService: ClientService,
    private formBuilder: FormBuilder,
    private utilService: UtilService,

  ) {
  }


  ngOnInit(): void {
  }

  onClose() {
    this.close.emit();
  }
}
