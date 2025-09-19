/* eslint-disable prettier/prettier */
import { ChangeDetectorRef, Component, EventEmitter, Injector, OnInit, Output } from "@angular/core";
import { AppComponentBase } from "../../../shared/app-component-base";
import { FormsModule } from "@angular/forms";
import { AbpModalHeaderComponent } from "../../../shared/components/modal/abp-modal-header.component";
import { AbpValidationSummaryComponent } from "../../../shared/components/validation/abp-validation.summary.component";
import { AbpModalFooterComponent } from "../../../shared/components/modal/abp-modal-footer.component";
import { LocalizePipe } from "../../../shared/pipes/localize.pipe";
import { CreateTaskDto, PriorityKind, TaskServiceProxy } from "../../../shared/service-proxies/service-proxies";
import { BsModalRef } from "ngx-bootstrap/modal";
import { NgFor, NgIf } from "@node_modules/@angular/common";

@Component({
    templateUrl: './create-task-dialog.component.html',
    standalone: true,
    imports: [
        FormsModule,
        AbpModalHeaderComponent,
        AbpValidationSummaryComponent,
        AbpModalFooterComponent,
        LocalizePipe,
        NgIf,
        NgFor,
    ],
})
export class CreateTaskDialogComponent extends AppComponentBase implements OnInit {

    @Output() onSave = new EventEmitter<any>();

    saving: boolean;
    task = new CreateTaskDto();
    priorityOptions: any[] = [];

    ui = {
        startDate: '' as string,
        dueDate: '' as string,
        labelsCsv: '' as string
    };

    constructor(
        injector: Injector,
        public _taskService: TaskServiceProxy,
        public bsModalRef: BsModalRef,
        private cd: ChangeDetectorRef,
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.saving = false;
        this.task.priority = PriorityKind._1;
        this.priorityOptions = this.getPriorities();
    }

    onEstimateHoursChange = (val: any) => {
        this.task.estimateHours = this.toNumberOrUndefined(val);
    };

    onStoryPointsChange = (val: any) => {
        this.task.storyPoints = this.toIntOrUndefined(val);
    };

    onLabelsCsvChange = (val: any) => {
        // normaliza e grava no DTO (pode usar lower=true se quiser forçar minúsculas)
        this.task.labelsCsv = this.normalizeLabelsCsv(val, /*lower*/ false);
        // mantém o input exibindo o valor normalizado
        this.ui.labelsCsv = this.task.labelsCsv ?? '';
    };

    save(): void {
        this.saving = true;

        this.task.startDate = this.toMomentDate(this.ui.startDate);
        this.task.dueDate = this.toMomentDate(this.ui.dueDate);

        this._taskService.create(this.task)
            .subscribe(
                () => {
                    this.notify.info(this.l('SavedSuccessfully'));
                    this.bsModalRef.hide();
                    this.onSave.emit();
                },
                () => {
                    this.saving = false;
                }
            );
    }

}
