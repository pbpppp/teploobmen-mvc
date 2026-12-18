(function ($) {
    'use strict';

    if (!$ || !$.validator) {
        return;
    }

    function parseNumber(value) {
        if (typeof value !== 'string') {
            return NaN;
        }

        var normalized = value.trim()
            .replace(/\u2212/g, '-')
            .replace(',', '.');

        if (!/^[+-]?(?:\d+(?:\.\d*)?|\.\d+)(?:[eE][+-]?\d+)?$/.test(normalized)) {
            return NaN;
        }

        var number = Number(normalized);
        return isFinite(number) ? number : NaN;
    }

    // Дробный разделитель в полях может быть как запятой, так и точкой.
    $.validator.methods.number = function (value, element) {
        return this.optional(element) || !isNaN(parseNumber(value));
    };

    $.validator.methods.range = function (value, element, param) {
        var number = parseNumber(value);
        return this.optional(element) ||
            (!isNaN(number) && number >= param[0] && number <= param[1]);
    };

    $.extend($.validator.messages, {
        required: 'Заполните поле.',
        number: 'Введите число.',
        range: $.validator.format('Введите значение от {0} до {1}.'),
        email: 'Введите корректный e-mail.'
    });
})(jQuery);
