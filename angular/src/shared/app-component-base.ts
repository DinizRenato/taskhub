/* eslint-disable prettier/prettier */
import { Injector, ElementRef } from '@angular/core';
import { AppConsts } from '@shared/AppConsts';
import {
    LocalizationService,
    PermissionCheckerService,
    FeatureCheckerService,
    NotifyService,
    SettingService,
    MessageService,
    AbpMultiTenancyService,
} from 'abp-ng2-module';

import { AppSessionService } from '@shared/session/app-session.service';
import { PrimengTableHelper } from 'shared/helpers/PrimengTableHelper';
import moment from 'moment';
import { priorityName, statusName, priorityOptions } from './task-enums-ui';

export abstract class AppComponentBase {
    localizationSourceName = AppConsts.localization.defaultLocalizationSourceName;

    localization: LocalizationService;
    permission: PermissionCheckerService;
    feature: FeatureCheckerService;
    notify: NotifyService;
    setting: SettingService;
    message: MessageService;
    multiTenancy: AbpMultiTenancyService;
    appSession: AppSessionService;
    elementRef: ElementRef;
    primengTableHelper: PrimengTableHelper;
    priorities: { id: number, name: string }[] = [];

    constructor(injector: Injector) {
        this.localization = injector.get(LocalizationService);
        this.permission = injector.get(PermissionCheckerService);
        this.feature = injector.get(FeatureCheckerService);
        this.notify = injector.get(NotifyService);
        this.setting = injector.get(SettingService);
        this.message = injector.get(MessageService);
        this.multiTenancy = injector.get(AbpMultiTenancyService);
        this.appSession = injector.get(AppSessionService);
        this.elementRef = injector.get(ElementRef);
        this.primengTableHelper = new PrimengTableHelper();
    }

    l(key: string, ...args: any[]): string {
        let localizedText = this.localization.localize(key, this.localizationSourceName);

        if (!localizedText) {
            localizedText = key;
        }

        if (!args || !args.length) {
            return localizedText;
        }

        args.unshift(localizedText);
        return abp.utils.formatString.apply(this, args);
    }

    isGranted(permissionName: string): boolean {
        return this.permission.isGranted(permissionName);
    }

    getPriorities(): any[] {
        if (this.priorities.length) {
            return this.priorities;
        }
        this.priorities = [
            { id: 0, name: this.l('Low') },
            { id: 1, name: this.l('Medium') },
            { id: 2, name: this.l('High') },
            { id: 3, name: this.l('Critical') },
        ];
        return this.priorities;
    }

    toMomentDate(dateInput: string): moment.Moment | undefined {
        if (!dateInput) {
            return undefined;
        }
        return moment(dateInput, 'YYYY-MM-DD').startOf('day');
    }

    toNumberOrUndefined(v: any): number | undefined {
        if (v === null || v === undefined) {
            return undefined;
        }

        if (typeof v === 'number') {
            return Number.isFinite(v) ? v : undefined;
        }

        const s = String(v).trim();
        if (!s) {
            return undefined;
        }

        const n = Number(s.replace(',', '.')); // tolera vírgula como decimal
        return Number.isFinite(n) ? n : undefined;
    }

    toIntOrUndefined(v: any): number | undefined {
        const n = this.toNumberOrUndefined(v);
        return n === undefined ? undefined : Math.trunc(n);
    }

    normalizeLabelsCsv(input: any, lower = false): string | undefined {
        if (input === null || input === undefined) {
            return undefined;
        }
        const s = String(input).trim();
        if (!s) {
            return undefined;
        }

        // aceita ; ou , como separador
        const parts = s.split(/[;,]+/).map(x => x.trim()).filter(Boolean);
        if (parts.length === 0) {
            return undefined;
        }

        const unique = Array.from(new Set(parts.map(x => (lower ? x.toLowerCase() : x))));
        const joined = unique.join(';');

        // respeita limite do backend (StringLength(1024))
        return joined.length > 1024 ? joined.slice(0, 1024) : joined;
    }

    displayPriority(p?: number) {
        return this.l(priorityName(p));
    }

    displayStatus(s?: number) {
        return this.l(statusName(s));
    }
}
