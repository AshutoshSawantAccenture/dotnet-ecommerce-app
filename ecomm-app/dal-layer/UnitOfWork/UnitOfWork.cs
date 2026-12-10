using ecomm_app.dal_layer.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DBContext _context;

        public IUserRepository UserRepository { get; }
        public UnitOfWork(DBContext context, IUserRepository userRepository)
        {
            _context = context;
            UserRepository = userRepository;
        }

        public void Commit() =>  _context.SaveChanges(); //commit changes to the database
        public void Rollback() => _context.Dispose();  //rollback changes by disposing the context (transaction rollback)
    }
}
