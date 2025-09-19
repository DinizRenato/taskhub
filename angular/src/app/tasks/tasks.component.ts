/* eslint-disable prettier/prettier */
import { ViewTaskDialogComponent } from './view-task/view-task-dialog.component';
import { ChangeDetectorRef, Component, Injector, ViewChild } from "@angular/core";
import { BsModalService, BsModalRef } from 'ngx-bootstrap/modal';
import { appModuleAnimation } from "../../shared/animations/routerTransition";
import { PagedListingComponentBase } from 'shared/paged-listing-component-base';
import { TaskDto, TaskDtoPagedResultDto, TaskServiceProxy } from "../../shared/service-proxies/service-proxies";
import { CreateTaskDialogComponent } from "./create-task/create-task-dialog.component";
import { Table, TableModule } from "primeng/table";
import { LazyLoadEvent, PrimeTemplate } from "primeng/api";
import { Paginator, PaginatorModule } from "primeng/paginator";
import { FormsModule } from "@angular/forms";
import { CommonModule, NgIf } from "@angular/common";
import { LocalizePipe } from "../../shared/pipes/localize.pipe";
import { finalize } from "rxjs/operators";
import { ActivatedRoute } from "@angular/router";
import { SharedModule } from "@shared/shared.module";

@Component({
    templateUrl: './tasks.component.html',
    animations: [appModuleAnimation()],
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        TableModule,
        PrimeTemplate,
        NgIf,
        PaginatorModule,
        LocalizePipe,
        SharedModule
    ],
})
export class TasksComponent extends PagedListingComponentBase<TaskDto> {
    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;

    tasks: TaskDto[] = [];
    keyword = '';
    isActive: boolean | null;
    advancedFiltersVisible = false;

    constructor(
        injector: Injector,
        private _modalService: BsModalService,
        private _taskService: TaskServiceProxy,
        private _activatedRoute: ActivatedRoute,
        cd: ChangeDetectorRef
    ) {
        super(injector, cd);
        this.keyword = this._activatedRoute.snapshot.queryParams['filterText'] || '';
    }
    createTask(): void {
        this.showCreateOrEditUserDialog();
    }

    editTask(task: TaskDto): void {
        // this.showCreateOrEditUserDialog(task.id);
    }

    aiTask(task: TaskDto) {
        const ref: BsModalRef = this._modalService.show(ViewTaskDialogComponent, {
            class: 'modal-lg',
            initialState: { task }
        });
    }

    list(event?: LazyLoadEvent): void {
        if (this.primengTableHelper.shouldResetPaging(event)) {
            this.paginator.changePage(0);

            if (this.primengTableHelper.records && this.primengTableHelper.records.length > 0) {
                return;
            }
        }

        this.primengTableHelper.showLoadingIndicator();

        this._taskService
            .getList(
            /* status */ undefined,
            /* priority */ undefined,
            /* filter */ undefined,
                this.primengTableHelper.getSorting(this.dataTable),
                this.primengTableHelper.getSkipCount(this.paginator, event),
                this.primengTableHelper.getMaxResultCount(this.paginator, event)
            )
            .pipe(finalize(() => this.primengTableHelper.hideLoadingIndicator()))
            .subscribe((result: TaskDtoPagedResultDto) => {
                this.primengTableHelper.records = result.items;
                this.primengTableHelper.totalRecordsCount = result.totalCount;
                this.cd.detectChanges();
            });
    }

    delete(entity: TaskDto): void {
        abp.message.confirm(this.l('UserDeleteWarningMessage', entity.title), undefined, (result: boolean) => {
            if (result) {
                this._taskService.delete(entity.id).subscribe(() => {
                    abp.notify.success(this.l('SuccessfullyDeleted'));
                    this.refresh();
                });
            }
        });
    }

    private showCreateOrEditUserDialog(id?: string): void {
        let createOrEditUserDialog: BsModalRef;
        if (!id) {
            createOrEditUserDialog = this._modalService.show(CreateTaskDialogComponent, {
                class: 'modal-lg',
            });
        } else {
            // createOrEditUserDialog = this._modalService.show(EditUserDialogComponent, {
            //     class: 'modal-lg',
            //     initialState: {
            //         id: id,
            //     },
            // });
        }

        createOrEditUserDialog.content.onSave.subscribe(() => {
            this.refresh();
        });
    }

}
