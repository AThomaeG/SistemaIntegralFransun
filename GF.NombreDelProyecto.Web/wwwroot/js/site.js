'USE STRICT';

class GuardError extends Error {

    constructor(details, ...params) {

        super(params);

        if (Error.captureStackTrace) {
            Error.captureStackTrace(this, GuardError)
        }

        this.details = details;
        this.name = "GuardError";
        this.timeStamp = new Date();
    }
}

class Exception {

    static #style = 'color: #ffffff; background-color: #F44336; border-radius: 5px; padding: 0 10px';

    /**
     * @param {Error} exception - Exception to show.
     */
    static preview(exception) {

        const name = exception.name || 'Unknown',
            message = exception.message || 'Empty message';

        if (exception instanceof GuardError) {
            console.group(`%c${name}%c${message} `, this.#style, '/* no css */');
            console.error('Error', exception);
            console.table('Details', exception.details);
            console.groupEnd();
        }
        else {
            console.log(`%c${name}%c${message} `, this.#style, '/* no css */');
            console.error('Error', exception);
            console.groupEnd();
        }
    }
}

class Guard {

    /**
     * @param {any} value - Value to validate.
     * @param {string} name - Name of the value.
     * @param {any} callBack - Function to callback when fail.
     * @returns {Error}
     */
    static AgainstUndefined(value, name, callBack = null) {

        if (value == undefined) {

            if (callBack) {
                callBack();
            }
            else {

                const details = {
                    caller: [],
                    ruleName: 'AgainstUndefined',
                    rule: '[value] == undefined',
                    valueName: name,
                    value: value
                };

                throw new GuardError(details, 'Parametter can´t be undefined.');
            }
        }
    }

    /**
     * @param {any} value - Value to validate.
     * @param {string} name - Name of the value.
     * @param {any} callBack - Function to callback when fail.
     * @returns {Error}
     */
    static AgainstNull(value, name, callBack = null) {

        if (value == undefined || value == null) {

            if (callBack) {
                callBack();
            }
            else {

                const details = {
                    caller: [],
                    ruleName: 'AgainstNull',
                    rule: '([value] == undefined) || ([value] == null)',
                    valueName: name,
                    value: value
                };

                throw new GuardError(details, 'Parametter can´t be null or undefined.');
            }
        }
    }

    /**
     * @param {any} value - Value to validate.
     * @param {string} name - Name of the value.
     * @param {any} callBack - Function to callback when fail.
     * @returns {Error}
     */
    static AgainstString(value, name, callBack = null) {

        if (typeof value === 'string') {

            if (callBack) {
                callBack();
            }
            else {

                const details = {
                    caller: [],
                    ruleName: 'AgainstString',
                    rule: 'typeof [value] === string',
                    valueName: name,
                    value: value
                };

                throw new GuardError(details, 'Parametter can´t be a string.');
            }
        }
    }

    /**
     * @param {number} value - Value to validate.
     * @param {string} name - Name of the value.
     * @param {any} callBack - Function to callback when fail.
     * @returns {Error}
     */
    static AgainstZero(value = 0, name, callBack = null) {

        if (value <= 0) {

            if (callBack) {
                callBack();
            }
            else {

                const details = {
                    caller: [],
                    ruleName: 'AgainstZero',
                    rule: '[value] <= 0',
                    valueName: name,
                    value: value
                };

                throw new GuardError(details, 'Parametter value can´t zero or less.');
            }
        }
    }
}

class Debug {

    static #style = 'color: #ffffff; background-color: #F5A236; border-radius: 5px; padding: 0 10px';

    /**
     * @param {boolean} condition - Condition to evaluate.
     * @param {string} name - Name of the asset.
     * @param {string} message - Message to show on console.
     * @returns {boolean}
     */
    static assert(condition, name, message) {

        if (!condition) {
            console.log(`%c${name}%c${message} `, this.#style, '/* no css */');
            return false;
        }
        else {
            return true;
        }
    }
}

class Formatters {

    static #formatterTwoDigits = new Intl.NumberFormat('en-US', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });

    static #formatterTreeDigits = new Intl.NumberFormat('en-US', {
        minimumFractionDigits: 3,
        maximumFractionDigits: 3
    });

    static #formatterFourDigits = new Intl.NumberFormat('en-US', {
        minimumFractionDigits: 4,
        maximumFractionDigits: 4
    });

    /**
     * @returns {string}
     * @param {number} formatterRawValue - Value to apply format.
     */
    static twoDigitsString(formatterRawValue) {

        try {
            Guard.AgainstNull(formatterRawValue, "formatterRawValue");
            Guard.AgainstString(formatterRawValue, "formatterRawValue");
        }
        catch (error) {

            if (error instanceof GuardError) {
                error.details.caller.push('Formatters.TwoDigitsString');
            }

            throw error;
        }

        return this.#formatterTwoDigits.format(formatterRawValue);
    }

    /**
     * @returns {number}
     * @param {number} formatterValue - Value to apply format.
     */
    static twoDigits(formatterValue) {

        try {
            Guard.AgainstNull(formatterValue, "formatterValue");
            Guard.AgainstString(formatterValue, "formatterValue");
        }
        catch (error) {

            if (error instanceof GuardError) {
                error.details.caller.push('Formatters.TwoDigits');
            }

            throw error;
        }

        formatterValue = formatterValue.toFixed(2);
        formatterValue = parseFloat(formatterValue);
        return formatterValue;
    }

    /**
     * @returns {string}
     * @param {number} formatterRawValue - Value to apply format.
     */
    static fourDigitsString(formatterRawValue) {

        try {
            Guard.AgainstNull(formatterRawValue, "formatterRawValue");
            Guard.AgainstString(formatterRawValue, "formatterRawValue");
        }
        catch (error) {

            if (error instanceof GuardError) {
                error.details.caller.push('Formatters.FourDigitsString');
            }

            throw error;
        }

        return this.#formatterFourDigits.format(formatterRawValue);
    }

    /**
     * @returns {number}
     * @param {number} formatterValue - Value to apply format.
     */
    static fourDigits(formatterValue) {

        try {
            Guard.AgainstNull(formatterValue, "formatterValue");
            Guard.AgainstString(formatterValue, "formatterValue");
        }
        catch (error) {

            if (error instanceof GuardError) {
                error.details.caller.push('Formatters.FourDigits');
            }

            throw error;
        }

        formatterValue = formatterValue.toFixed(4);
        formatterValue = parseFloat(formatterValue);
        return formatterValue;
    }

    /**
     * @returns {Date}
     * @param {string} stringValue - Value to apply format.
     */
    static stringToDate(stringValue) {

        try {
            Guard.AgainstNull(stringValue, "stringValue");
        }
        catch (error) {

            if (error instanceof GuardError) {
                error.details.caller.push('Formatters.stringToDate');
            }

            throw error;
        }

        const arr = stringValue.split('-').map(e => parseInt(e));
        const date = new Date(arr[0], arr[1] - 1, arr[2]);

        return date;
    }

    /**
     * @returns {string}
     * @param {number} formatterRawValue - Value to apply format.
     */
    static treeDigitsString(formatterRawValue) {

        try {
            Guard.AgainstNull(formatterRawValue, "formatterRawValue");
            Guard.AgainstString(formatterRawValue, "formatterRawValue");
        }
        catch (error) {

            if (error instanceof GuardError) {
                error.details.caller.push('Formatters.TreeDigitsString');
            }

            throw error;
        }

        return this.#formatterTreeDigits.format(formatterRawValue);
    }

    /**
     * @returns {number}
     * @param {number} formatterValue - Value to apply format.
     */
    static treeDigits(formatterValue) {

        try {
            Guard.AgainstNull(formatterValue, "formatterValue");
            Guard.AgainstString(formatterValue, "formatterValue");
        }
        catch (error) {

            if (error instanceof GuardError) {
                error.details.caller.push('Formatters.TreeDigits');
            }

            throw error;
        }

        formatterValue = formatterValue.toFixed(3);
        formatterValue = parseFloat(formatterValue);
        return formatterValue;
    }
}

class Sounds {

    static #baseUrl = "https://" + window.location.host + "/audio/";

    static CreateSound(sound) {

        const audio = new Audio();

        audio.addEventListener('error', function failed(e) {
            console.log("COULD NOT LOAD AUDIO");
        });

        //audio.addEventListener('canplaythrough', function (event) {
        //    audio.play();
        //}, false);

        audio.src = this.#baseUrl + sound;
        audio.load();

        return audio;
    }

    static PositiveSource = this.CreateSound('Positive.mp3');
    static CorrectSource = this.CreateSound('Correct.mp3');
    static TocSource = this.CreateSound('Toc.mp3');

    static Positive() { this.PositiveSource.play(); }
    static Correct() { this.CorrectSource.play(); }
    static Toc() { this.TocSource.play(); }
}

class Pagination {

    static Paginate(array = [], currentPage = 1, pageSize = 10) {

        if (array == undefined || array == null || array.length === 0) {
            return [];
        }

        // human-readable page numbers usually start with 1, so we reduce 1 in the first argument
        return array.slice((currentPage - 1) * pageSize, currentPage * pageSize);
    }

    static Calculate(totalItems = 0, currentPage = 0, pageSize = 0, maxPages = 0) {

        // calculate total pages
        const totalPages = Math.ceil(totalItems / pageSize);

        // ensure current page isn't out of range
        if (currentPage < 1) {
            currentPage = 1;
        }
        else if (currentPage > totalPages) {
            currentPage = totalPages;
        }

        let startPage = 0, endPage = 0;

        if (totalPages <= maxPages) {
            // total pages less than max so show all pages
            startPage = 1;
            endPage = totalPages;
        }
        else {

            // total pages more than max so calculate start and end pages
            const maxPagesBeforeCurrentPage = Math.floor(maxPages / 2);
            const maxPagesAfterCurrentPage = Math.ceil(maxPages / 2) - 1;

            if (currentPage <= maxPagesBeforeCurrentPage) {
                // current page near the start
                startPage = 1;
                endPage = maxPages;
            }
            else if (currentPage + maxPagesAfterCurrentPage >= totalPages) {
                // current page near the end
                startPage = totalPages - maxPages + 1;
                endPage = totalPages;
            }
            else {
                // current page somewhere in the middle
                startPage = currentPage - maxPagesBeforeCurrentPage;
                endPage = currentPage + maxPagesAfterCurrentPage;
            }
        }

        // calculate start and end item indexes
        const startIndex = (currentPage - 1) * pageSize;
        const endIndex = Math.min(startIndex + pageSize - 1, totalItems - 1);

        // return object with all pager properties required by the view
        return {
            totalPages: totalPages,
            startPage: startPage,
            endPage: endPage,
            startIndex: startIndex,
            endIndex: endIndex
        }
    }
}