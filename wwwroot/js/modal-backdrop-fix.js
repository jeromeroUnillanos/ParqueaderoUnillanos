// Global modal/backdrop cleanup handlers
(function () {
    // Remove orphan backdrops when any modal is hidden
    $(document).on('hidden.bs.modal', function () {
        $('.modal-backdrop').remove();
        $('body').removeClass('modal-open');
    });

    // Fallback: clicking on backdrop removes it
    $(document).on('click', '.modal-backdrop', function () {
        $(this).remove();
        $('body').removeClass('modal-open');
    });

    // Global AJAX error handler: ensure modals & backdrops are cleaned up
    $(document).ajaxError(function () {
        // Hide any shown Bootstrap modals safely
        $('.modal.show').each(function () {
            try {
                var inst = bootstrap.Modal.getInstance(this) || new bootstrap.Modal(this);
                inst.hide();
            } catch (e) {
                try { $(this).modal('hide'); } catch (e2) { }
            }
        });

        // Remove orphan backdrops and body class
        $('.modal-backdrop').remove();
        $('body').removeClass('modal-open');
    });

    // Periodic cleanup: if backdrop exists but no modal is shown, remove backdrop
    setInterval(function () {
        if ($('.modal-backdrop').length > 0 && $('.modal.show').length === 0) {
            $('.modal-backdrop').remove();
            $('body').removeClass('modal-open');
        }
    }, 2000);
})();
