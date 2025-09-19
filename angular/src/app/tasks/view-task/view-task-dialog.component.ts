import { StatusKind } from './../../../shared/service-proxies/service-proxies';
/* eslint-disable prettier/prettier */
import { ChangeDetectorRef, Component, EventEmitter, Injector, OnInit, Output } from "@angular/core";
import { AppComponentBase } from "../../../shared/app-component-base";
import { FormsModule } from "@angular/forms";
import { AbpModalHeaderComponent } from "../../../shared/components/modal/abp-modal-header.component";
import { AbpValidationSummaryComponent } from "../../../shared/components/validation/abp-validation.summary.component";
import { AbpModalFooterComponent } from "../../../shared/components/modal/abp-modal-footer.component";
import { LocalizePipe } from "../../../shared/pipes/localize.pipe";
import { BsModalRef } from "ngx-bootstrap/modal";
import { DatePipe, NgIf } from "@angular/common";
import { TaskDto } from "@shared/service-proxies/service-proxies";

@Component({
    templateUrl: './view-task-dialog.component.html',
    standalone: true,
    imports: [
        FormsModule,
        LocalizePipe,
        NgIf,
        DatePipe
    ],
})
export class ViewTaskDialogComponent extends AppComponentBase {

    task!: TaskDto;

    constructor(
        injector: Injector,
        public bsModalRef: BsModalRef) {
        super(injector);
    }
}
