import { TaskhubTemplatePage } from './app.po';

describe('Taskhub App', function () {
    let page: TaskhubTemplatePage;

    beforeEach(() => {
        page = new TaskhubTemplatePage();
    });

    it('should display message saying app works', () => {
        page.navigateTo();
        expect(page.getParagraphText()).toEqual('app works!');
    });
});
